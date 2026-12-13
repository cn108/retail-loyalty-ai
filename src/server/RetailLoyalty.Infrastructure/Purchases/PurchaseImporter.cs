using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Catalogue;
using RetailLoyalty.Domain.Purchases;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Purchases;

/// <summary>
/// Stores a purchase batch for one customer. A repeated idempotency key returns the
/// stored batch, and a purchase whose external reference already exists is skipped.
/// A row that fails validation is recorded as an issue while valid rows still land,
/// so a partially valid batch is reported honestly.
/// </summary>
internal sealed class PurchaseImporter(RetailLoyaltyDbContext db, IClock clock) : IPurchaseImporter
{
    public async Task<PurchaseImportOutcome> ImportAsync(
        Guid customerId,
        PurchaseBatchRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var sourceLabel = (request.SourceLabel ?? string.Empty).Trim();
        var key = (request.IdempotencyKey ?? string.Empty).Trim();

        var stored = await db.ImportBatches
            .AsNoTracking()
            .Include(batch => batch.Issues)
            .FirstOrDefaultAsync(
                batch => batch.CustomerId == customerId
                    && batch.SourceLabel == sourceLabel
                    && batch.IdempotencyKey == key,
                cancellationToken)
            .ConfigureAwait(false);

        if (stored is not null)
        {
            return new PurchaseImportOutcome(
                stored.Id,
                stored.Status,
                0,
                0,
                stored.Issues
                    .OrderBy(issue => issue.LineNumber)
                    .Select(issue => (issue.LineNumber, issue.Reason))
                    .ToArray(),
                Duplicate: true);
        }

        var now = clock.UtcNow;
        var batch = ImportBatch.Create(customerId, sourceLabel, key, now);

        var knownReferences = await db.Purchases
            .Where(purchase => purchase.CustomerId == customerId)
            .Select(purchase => purchase.ExternalReference)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var references = new HashSet<string>(knownReferences, StringComparer.OrdinalIgnoreCase);

        var retailerIds = await db.Retailers
            .Select(retailer => retailer.Id)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var gtins = request.Rows
            .SelectMany(row => row.Lines)
            .Select(line => line.Gtin)
            .Where(gtin => !string.IsNullOrWhiteSpace(gtin))
            .Select(gtin => gtin!)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        var products = await db.CanonicalProducts
            .Where(product => gtins.Contains(product.Gtin))
            .ToDictionaryAsync(product => product.Gtin, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        var imported = 0;
        var skipped = 0;
        var issues = new List<(int LineNumber, string Reason)>();

        for (var index = 0; index < request.Rows.Count; index++)
        {
            var lineNumber = index + 1;
            var row = request.Rows[index];

            try
            {
                if (!retailerIds.Contains(row.RetailerId))
                {
                    throw new ArgumentException("The retailer is not in the demo data.");
                }

                var reference = (row.ExternalReference ?? string.Empty).Trim();
                if (reference.Length > 0 && references.Contains(reference))
                {
                    skipped++;
                    continue;
                }

                var purchase = BuildPurchase(customerId, sourceLabel, row, products, now);
                references.Add(reference);
                db.Purchases.Add(purchase);
                imported++;
            }
            catch (Exception exception) when (exception is ArgumentException or ArgumentOutOfRangeException)
            {
                issues.Add((lineNumber, exception.Message));
            }
        }

        batch.Complete(imported, skipped, issues, now);
        db.ImportBatches.Add(batch);

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new PurchaseImportOutcome(
            batch.Id,
            batch.Status,
            imported,
            skipped,
            issues,
            Duplicate: false);
    }

    private static Purchase BuildPurchase(
        Guid customerId,
        string sourceLabel,
        PurchaseImportRow row,
        Dictionary<string, CanonicalProduct> products,
        DateTimeOffset now)
    {
        if (row.Lines is null || row.Lines.Count == 0)
        {
            throw new ArgumentException("A purchase row needs at least one line.");
        }

        var purchase = Purchase.Create(
            customerId,
            row.RetailerId,
            row.StoreId,
            row.ExternalReference,
            row.Currency,
            row.OccurredAt,
            sourceLabel,
            importedAt: now);

        foreach (var line in row.Lines)
        {
            var gtin = string.IsNullOrWhiteSpace(line.Gtin) ? null : line.Gtin.Trim();
            var canonicalProductId = gtin is not null && products.TryGetValue(gtin, out var product)
                ? product.Id
                : (Guid?)null;

            purchase.AddItem(line.RawDescription, gtin, canonicalProductId, line.Quantity, line.UnitPrice);
        }

        return purchase;
    }
}

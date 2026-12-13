using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Catalogue;
using RetailLoyalty.Domain.Connectors;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Catalogue;

/// <summary>
/// Turns a connector snapshot into stored listings. Canonical products are found or
/// created by GTIN only; brand and pack size differences lower the confidence and
/// send the listing to review, so nothing is merged on a name.
/// </summary>
internal sealed class CatalogueImporter(RetailLoyaltyDbContext db, IClock clock) : ICatalogueImporter
{
    public async Task<CatalogueImportResult> ImportAsync(
        Guid retailerId,
        ConnectorCatalogueSnapshot snapshot,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        if (retailerId == Guid.Empty)
        {
            throw new ArgumentException("An import needs a retailer id.", nameof(retailerId));
        }

        var gtins = snapshot.Items.Select(item => item.Gtin).Distinct().ToArray();

        var canonicalProducts = await db.CanonicalProducts
            .Where(product => gtins.Contains(product.Gtin))
            .ToDictionaryAsync(product => product.Gtin, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        var listings = await db.RetailerListings
            .Where(listing => listing.RetailerId == retailerId)
            .ToDictionaryAsync(listing => listing.Gtin, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        var now = clock.UtcNow;
        var created = 0;
        var updated = 0;
        var matched = 0;
        var needsReview = 0;

        foreach (var item in snapshot.Items)
        {
            canonicalProducts.TryGetValue(item.Gtin, out var product);

            var decision = ProductMatching.Evaluate(product, item.Brand, item.Unit);

            if (product is null)
            {
                product = CanonicalProduct.Create(
                    item.Gtin,
                    item.Name,
                    item.Brand,
                    item.Category,
                    item.Unit,
                    now);

                db.CanonicalProducts.Add(product);
                canonicalProducts[item.Gtin] = product;
            }

            if (!listings.TryGetValue(item.Gtin, out var listing))
            {
                listing = RetailerListing.Create(
                    retailerId,
                    item.Gtin,
                    item.Name,
                    item.Brand,
                    item.Category,
                    item.Unit,
                    item.Price,
                    item.Currency,
                    item.SourceLabel,
                    item.SourceTimestamp,
                    now);

                db.RetailerListings.Add(listing);
                listings[item.Gtin] = listing;
                created++;
            }
            else
            {
                listing.RefreshValues(
                    item.Name,
                    item.Brand,
                    item.Category,
                    item.Unit,
                    item.Price,
                    item.Currency,
                    item.SourceLabel,
                    item.SourceTimestamp,
                    now);
                updated++;
            }

            listing.ApplyMatch(product.Id, decision, now);

            if (decision.State == MatchState.NeedsReview)
            {
                needsReview++;
            }
            else
            {
                matched++;
            }
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new CatalogueImportResult(created, updated, matched, needsReview);
    }
}

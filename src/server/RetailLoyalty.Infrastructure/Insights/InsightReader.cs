using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Insights;
using RetailLoyalty.Domain.Insights;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Insights;

/// <summary>
/// Builds repeat-purchase insights from stored synthetic purchases. The grouping
/// and the arithmetic live in the domain calculator, so the same data always gives
/// the same answer and the API only shapes it.
/// </summary>
internal sealed class InsightReader(RetailLoyaltyDbContext db, IClock clock) : IInsightReader
{
    public async Task<IReadOnlyList<RepeatPurchaseView>> ReadRepeatPurchasesAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var products = await LoadAsync(customerId, cancellationToken).ConfigureAwait(false);

        return products
            .OrderByDescending(product => product.Estimate.PurchaseCount)
            .ThenBy(product => product.Name, StringComparer.Ordinal)
            .Select(product => new RepeatPurchaseView(
                product.ProductId,
                product.Name,
                product.Brand,
                product.Unit,
                product.Currency,
                product.Estimate.PurchaseCount,
                product.Estimate.IntervalCount,
                product.Estimate.MedianIntervalDays,
                product.Estimate.TypicalQuantity,
                product.Spend,
                product.Estimate.LastPurchasedAt,
                ReplenishmentCalculator.CalculationVersion))
            .ToArray();
    }

    public async Task<IReadOnlyList<ReplenishmentView>> ReadReplenishmentsAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var products = await LoadAsync(customerId, cancellationToken).ConfigureAwait(false);
        var dismissed = await ReadDismissedAsync(customerId, cancellationToken).ConfigureAwait(false);
        var asOf = clock.UtcNow;

        return products
            .Select(product => ToView(product, dismissed.Contains(product.ProductId), asOf))
            .OrderBy(view => view.WindowStart ?? DateTimeOffset.MaxValue)
            .ThenBy(view => view.ProductName, StringComparer.Ordinal)
            .ToArray();
    }

    public async Task<InsightsSummaryView> ReadSummaryAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var products = await LoadAsync(customerId, cancellationToken).ConfigureAwait(false);
        var dismissed = await ReadDismissedAsync(customerId, cancellationToken).ConfigureAwait(false);
        var asOf = clock.UtcNow;

        var views = products
            .Select(product => ToView(product, dismissed.Contains(product.ProductId), asOf))
            .ToArray();

        var nextUp = views
            .Where(view => view.HasSufficientHistory && !view.Dismissed)
            .OrderBy(view => view.WindowStart)
            .Take(3)
            .ToArray();

        return new InsightsSummaryView(
            ProductsWithHistory: views.Length,
            RepeatPurchases: views.Count(view => view.HasSufficientHistory),
            DueNow: views.Count(view => view.Status == ReplenishmentStatus.Due && !view.Dismissed),
            Overdue: views.Count(view => view.Status == ReplenishmentStatus.Overdue && !view.Dismissed),
            InsufficientHistory: views.Count(view => !view.HasSufficientHistory),
            Dismissed: views.Count(view => view.Dismissed),
            NextUp: nextUp,
            CalculationVersion: ReplenishmentCalculator.CalculationVersion,
            CalculatedAt: asOf);
    }

    private async Task<IReadOnlySet<Guid>> ReadDismissedAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var ids = await db.InsightDismissals
            .AsNoTracking()
            .Where(row => row.CustomerId == customerId)
            .Select(row => row.CanonicalProductId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return ids.ToHashSet();
    }

    private async Task<IReadOnlyList<ProductInsight>> LoadAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var rows = await (from item in db.PurchaseItems.AsNoTracking()
                          join purchase in db.Purchases.AsNoTracking()
                              on item.PurchaseId equals purchase.Id
                          join product in db.CanonicalProducts.AsNoTracking()
                              on item.CanonicalProductId equals (Guid?)product.Id
                          where purchase.CustomerId == customerId
                          select new
                          {
                              ProductId = product.Id,
                              product.Name,
                              product.Brand,
                              product.Unit,
                              purchase.Currency,
                              item.PurchaseId,
                              purchase.OccurredAt,
                              item.Quantity,
                              item.UnitPrice,
                          })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var asOf = clock.UtcNow;

        return rows
            .GroupBy(row => row.ProductId)
            .Select(group =>
            {
                var first = group.First();
                var occurrences = group
                    .Select(row => new PurchaseOccurrence(
                        row.PurchaseId,
                        row.ProductId,
                        row.OccurredAt,
                        row.Quantity,
                        row.UnitPrice))
                    .ToArray();

                var spend = group.Sum(row =>
                    decimal.Round(row.Quantity * row.UnitPrice, 2, MidpointRounding.AwayFromZero));

                return new ProductInsight(
                    first.ProductId,
                    first.Name,
                    first.Brand,
                    first.Unit,
                    first.Currency,
                    spend,
                    ReplenishmentCalculator.Calculate(occurrences, asOf));
            })
            .ToArray();
    }

    private static ReplenishmentView ToView(ProductInsight product, bool dismissed, DateTimeOffset asOf) =>
        new(
            product.ProductId,
            product.Name,
            product.Brand,
            product.Unit,
            product.Currency,
            product.Estimate.PurchaseCount,
            product.Estimate.IntervalCount,
            product.Estimate.MedianIntervalDays,
            product.Estimate.VariabilityDays,
            product.Estimate.TypicalQuantity,
            product.Estimate.LastPurchasedAt,
            product.Estimate.WindowStart,
            product.Estimate.WindowEnd,
            product.Estimate.Status,
            product.Estimate.Confidence,
            product.Estimate.HasSufficientHistory,
            dismissed,
            InsightReasonText.Describe(product.Estimate.Reasons),
            ReplenishmentCalculator.CalculationVersion,
            asOf);

    private sealed record ProductInsight(
        Guid ProductId,
        string Name,
        string Brand,
        string Unit,
        string Currency,
        decimal Spend,
        ReplenishmentEstimate Estimate);
}

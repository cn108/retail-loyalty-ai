using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Promotions;
using RetailLoyalty.Domain.Promotions;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Promotions;

/// <summary>
/// Calculates customer offers and the three savings measures from stored synthetic
/// data. Eligibility and money arithmetic live in the domain; this class only joins
/// purchases, live promotions and listings and shapes the result.
/// </summary>
internal sealed class OfferReader(RetailLoyaltyDbContext db, IClock clock) : IOfferReader
{
    private const string PotentialBasis = "Offer price compared with the retailer's listed price";
    private const string ObservedBasis = "Average price you paid compared with the cheapest current listing";
    private const string RealisedBasis = "Your completed demo purchase compared with the highest current listing";
    private const string ReferenceCurrency = "GBP";

    public async Task<IReadOnlyList<OfferView>> ReadOffersAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var snapshot = await LoadAsync(customerId, cancellationToken).ConfigureAwait(false);

        return snapshot.Offers
            .Where(offer => offer.Eligible)
            .OrderByDescending(offer => offer.PotentialSaving ?? 0m)
            .ThenBy(offer => offer.Title, StringComparer.Ordinal)
            .ToArray();
    }

    public async Task<OfferView?> ReadOfferAsync(
        Guid customerId,
        Guid promotionId,
        CancellationToken cancellationToken)
    {
        var snapshot = await LoadAsync(customerId, cancellationToken).ConfigureAwait(false);
        return snapshot.Offers.FirstOrDefault(offer => offer.PromotionId == promotionId);
    }

    public async Task<SavingsSummaryView> ReadSavingsAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var snapshot = await LoadAsync(customerId, cancellationToken).ConfigureAwait(false);

        return new SavingsSummaryView(
            Group(
                SavingKind.Potential,
                "Potential savings",
                "The best current eligible offer for each product, compared with the retailer's listed price. Not money you have saved.",
                snapshot.PotentialLines,
                snapshot.Currency),
            Group(
                SavingKind.Observed,
                "Observed differences",
                "The cheapest current listing compared with the average price you paid. No purchase was made at that price.",
                snapshot.ObservedLines,
                snapshot.Currency),
            Group(
                SavingKind.RealisedDemo,
                "Realised demo savings",
                "A completed synthetic purchase compared with the highest current listing. Illustrative demo data only.",
                snapshot.RealisedLines,
                snapshot.Currency),
            "Potential, observed and realised demo savings are separate measures. They are never added together.",
            SavingsCalculator.CalculationVersion,
            snapshot.CalculatedAt);
    }

    private async Task<Snapshot> LoadAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;

        var purchaseRows = await (from item in db.PurchaseItems.AsNoTracking()
                                  join purchase in db.Purchases.AsNoTracking()
                                      on item.PurchaseId equals purchase.Id
                                  join product in db.CanonicalProducts.AsNoTracking()
                                      on item.CanonicalProductId equals (Guid?)product.Id
                                  where purchase.CustomerId == customerId
                                  select new PurchaseRow(
                                      product.Id,
                                      product.Name,
                                      product.Unit,
                                      purchase.OccurredAt,
                                      item.Quantity,
                                      item.UnitPrice,
                                      purchase.Currency))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        if (purchaseRows.Count == 0)
        {
            return new Snapshot([], [], [], [], ReferenceCurrency, now);
        }

        var history = purchaseRows
            .GroupBy(row => row.ProductId)
            .Select(group =>
            {
                var last = group.OrderBy(row => row.OccurredAt).Last();
                var units = group.Sum(row => row.Quantity);
                var paid = group.Sum(row => row.UnitPrice * row.Quantity);
                var averagePaid = units == 0
                    ? 0m
                    : decimal.Round(paid / units, 4, MidpointRounding.AwayFromZero);

                return new ProductHistory(
                    last.ProductId,
                    last.ProductName,
                    last.Unit,
                    last.Quantity,
                    last.UnitPrice,
                    averagePaid,
                    last.Currency);
            })
            .ToDictionary(row => row.ProductId);

        var productIds = history.Keys.ToArray();

        var listingRows = await (from listing in db.RetailerListings.AsNoTracking()
                                 join retailer in db.Retailers.AsNoTracking()
                                     on listing.RetailerId equals retailer.Id
                                 join product in db.CanonicalProducts.AsNoTracking()
                                     on listing.CanonicalProductId equals product.Id
                                 where productIds.Contains(listing.CanonicalProductId)
                                 select new ListingRow(
                                     listing.RetailerId,
                                     retailer.Name,
                                     listing.CanonicalProductId,
                                     listing.Price,
                                     listing.Currency,
                                     listing.Unit,
                                     product.Unit))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var listingsByRetailer = listingRows.ToDictionary(
            row => (row.RetailerId, row.ProductId));

        var promotions = await db.Promotions
            .AsNoTracking()
            .Include(promotion => promotion.Products)
            .Where(promotion => promotion.Status != PromotionStatus.Archived)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var offers = new List<OfferView>();
        var potentialCandidates = new List<PotentialCandidate>();

        foreach (var promotion in promotions)
        {
            var coveredIds = promotion.Products
                .Select(product => product.CanonicalProductId)
                .Where(history.ContainsKey)
                .Distinct()
                .ToArray();

            if (coveredIds.Length == 0)
            {
                continue;
            }

            OfferCandidate? best = null;

            foreach (var productId in coveredIds)
            {
                if (!listingsByRetailer.TryGetValue((promotion.RetailerId, productId), out var listing))
                {
                    continue;
                }

                var historyRow = history[productId];
                var quote = PromotionPricing.Quote(promotion, listing.Price, quantity: 1, now);
                var unitsComparable = string.Equals(listing.Unit, listing.CanonicalUnit, StringComparison.Ordinal);
                var saving = quote.Eligible && quote.OfferPrice is { } offerPrice
                    ? SavingsCalculator.Calculate(
                        SavingKind.Potential,
                        listing.Price,
                        offerPrice,
                        quantity: 1,
                        listing.Currency,
                        unitsComparable,
                        PotentialBasis)
                    : null;

                if (best is null || (saving?.Amount ?? -1) > (best.Saving?.Amount ?? -1))
                {
                    best = new OfferCandidate(promotion, listing, quote, historyRow, saving);
                }
            }

            if (best is null)
            {
                continue;
            }

            if (best.Saving is { } potential)
            {
                potentialCandidates.Add(new PotentialCandidate(
                    best.History.ProductId,
                    new SavingLineView(
                        best.History.Name,
                        potential.ReferencePrice,
                        potential.ComparisonPrice,
                        potential.Quantity,
                        potential.Amount,
                        potential.Basis)));
            }

            offers.Add(new OfferView(
                best.Promotion.Id,
                best.Promotion.RetailerId,
                best.Listing.RetailerName,
                best.Promotion.Title,
                best.Promotion.Terms,
                best.Promotion.StatusAt(now).ToString(),
                best.Promotion.StartsAt,
                best.Promotion.EndsAt,
                best.Listing.Price,
                best.Quote.OfferPrice ?? best.Listing.Price,
                best.Saving?.Amount,
                best.Listing.Currency,
                best.Quote.Eligible,
                best.Promotion.MemberOnly,
                best.Promotion.Stackable,
                coveredIds.Select(id => history[id].Name).ToArray(),
                EligibilityReasonText.Describe(best.Quote.Reasons),
                PotentialBasis));
        }

        // Two offers on one product cannot both be used when they do not stack, so the
        // potential group keeps the best one per product instead of adding them.
        var potentialLines = potentialCandidates
            .GroupBy(candidate => candidate.ProductId)
            .Select(group => group.MaxBy(candidate => candidate.Line.Amount)!.Line)
            .OrderByDescending(line => line.Amount)
            .ToList();

        var observedLines = new List<SavingLineView>();
        var realisedLines = new List<SavingLineView>();

        foreach (var historyRow in history.Values)
        {
            var comparable = listingRows
                .Where(row => row.ProductId == historyRow.ProductId
                    && row.Currency == historyRow.Currency
                    && string.Equals(row.Unit, historyRow.Unit, StringComparison.Ordinal))
                .ToArray();

            if (comparable.Length == 0)
            {
                continue;
            }

            // Observed uses the quantity-weighted average price the customer actually
            // paid, so a receipt at today's cheapest price and an older, dearer
            // receipt produce a real difference rather than a fixed zero.
            var observed = SavingsCalculator.Calculate(
                SavingKind.Observed,
                historyRow.AveragePaidUnitPrice,
                comparable.Min(row => row.Price),
                quantity: 1,
                historyRow.Currency,
                unitsComparable: true,
                ObservedBasis);

            if (observed is not null)
            {
                observedLines.Add(new SavingLineView(
                    historyRow.Name,
                    observed.ReferencePrice,
                    observed.ComparisonPrice,
                    observed.Quantity,
                    observed.Amount,
                    observed.Basis));
            }

            var realised = SavingsCalculator.Calculate(
                SavingKind.RealisedDemo,
                comparable.Max(row => row.Price),
                historyRow.LastUnitPrice,
                historyRow.LastQuantity,
                historyRow.Currency,
                unitsComparable: true,
                RealisedBasis);

            if (realised is not null)
            {
                realisedLines.Add(new SavingLineView(
                    historyRow.Name,
                    realised.ReferencePrice,
                    realised.ComparisonPrice,
                    realised.Quantity,
                    realised.Amount,
                    realised.Basis));
            }
        }

        var currency = history.Values
            .GroupBy(row => row.Currency)
            .OrderByDescending(group => group.Count())
            .Select(group => group.Key)
            .FirstOrDefault() ?? ReferenceCurrency;

        return new Snapshot(offers, potentialLines, observedLines, realisedLines, currency, now);
    }

    private static SavingGroupView Group(
        SavingKind kind,
        string label,
        string definition,
        IReadOnlyList<SavingLineView> lines,
        string currency) =>
        new(
            kind.ToString(),
            label,
            definition,
            decimal.Round(lines.Sum(line => line.Amount), 2, MidpointRounding.AwayFromZero),
            currency,
            lines.Count,
            lines);

    private sealed record Snapshot(
        IReadOnlyList<OfferView> Offers,
        IReadOnlyList<SavingLineView> PotentialLines,
        IReadOnlyList<SavingLineView> ObservedLines,
        IReadOnlyList<SavingLineView> RealisedLines,
        string Currency,
        DateTimeOffset CalculatedAt);

    private sealed record PurchaseRow(
        Guid ProductId,
        string ProductName,
        string Unit,
        DateTimeOffset OccurredAt,
        int Quantity,
        decimal UnitPrice,
        string Currency);

    private sealed record ProductHistory(
        Guid ProductId,
        string Name,
        string Unit,
        int LastQuantity,
        decimal LastUnitPrice,
        decimal AveragePaidUnitPrice,
        string Currency);

    private sealed record ListingRow(
        Guid RetailerId,
        string RetailerName,
        Guid ProductId,
        decimal Price,
        string Currency,
        string Unit,
        string CanonicalUnit);

    private sealed record OfferCandidate(
        Promotion Promotion,
        ListingRow Listing,
        PromotionQuote Quote,
        ProductHistory History,
        Saving? Saving);

    private sealed record PotentialCandidate(Guid ProductId, SavingLineView Line);
}

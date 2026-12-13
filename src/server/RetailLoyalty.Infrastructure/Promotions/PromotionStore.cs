using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Promotions;
using RetailLoyalty.Domain.Promotions;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Promotions;

/// <summary>
/// Stores and reads one retailer's simulated promotions. Every query carries the
/// retailer id, so a promotion from another tenant cannot be read or changed.
/// </summary>
internal sealed class PromotionStore(RetailLoyaltyDbContext db) : IPromotionStore
{
    public async Task<RetailerPromotionsView> ReadForRetailerAsync(
        Guid retailerId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var views = await LoadViewsAsync(retailerId, now, cancellationToken).ConfigureAwait(false);

        return new RetailerPromotionsView(
            views,
            new PromotionSummaryView(
                views.Count,
                views.Count(view => view.Status == nameof(PromotionStatus.Active)),
                views.Count(view => view.Status == nameof(PromotionStatus.Scheduled)),
                views.Count(view => view.Status == nameof(PromotionStatus.Paused)),
                views.Count(view => view.Status == nameof(PromotionStatus.Expired))));
    }

    public async Task<PromotionView?> ReadOneAsync(
        Guid retailerId,
        Guid promotionId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var views = await LoadViewsAsync(retailerId, now, cancellationToken).ConfigureAwait(false);
        return views.FirstOrDefault(view => view.Id == promotionId);
    }

    public async Task<Promotion?> FindAsync(
        Guid retailerId,
        Guid promotionId,
        CancellationToken cancellationToken) =>
        await db.Promotions
            .Include(promotion => promotion.Products)
            .FirstOrDefaultAsync(
                promotion => promotion.Id == promotionId && promotion.RetailerId == retailerId,
                cancellationToken)
            .ConfigureAwait(false);

    public async Task AddAsync(Promotion promotion, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(promotion);

        db.Promotions.Add(promotion);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public Task SaveAsync(Promotion promotion, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(promotion);
        return db.SaveChangesAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PromotionView>> LoadViewsAsync(
        Guid retailerId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var retailerName = await db.Retailers
            .AsNoTracking()
            .Where(retailer => retailer.Id == retailerId)
            .Select(retailer => retailer.Name)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false)
            ?? "Retailer";

        var promotions = await db.Promotions
            .AsNoTracking()
            .Include(promotion => promotion.Products)
            .Where(promotion => promotion.RetailerId == retailerId)
            .OrderByDescending(promotion => promotion.StartsAt)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var productIds = promotions
            .SelectMany(promotion => promotion.Products)
            .Select(product => product.CanonicalProductId)
            .Distinct()
            .ToArray();

        var products = await db.CanonicalProducts
            .AsNoTracking()
            .Where(product => productIds.Contains(product.Id))
            .Select(product => new ProductRow(product.Id, product.Name, product.Unit))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var prices = await db.RetailerListings
            .AsNoTracking()
            .Where(listing => listing.RetailerId == retailerId
                && productIds.Contains(listing.CanonicalProductId))
            .Select(listing => new PriceRow(listing.CanonicalProductId, listing.Price, listing.Currency))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var productsById = products.ToDictionary(row => row.Id);
        var pricesByProduct = prices
            .GroupBy(row => row.CanonicalProductId)
            .ToDictionary(group => group.Key, group => group.First());

        return promotions
            .Select(promotion => ToView(promotion, retailerName, now, productsById, pricesByProduct))
            .ToArray();
    }

    private static PromotionView ToView(
        Promotion promotion,
        string retailerName,
        DateTimeOffset now,
        IReadOnlyDictionary<Guid, ProductRow> products,
        IReadOnlyDictionary<Guid, PriceRow> prices) =>
        new(
            promotion.Id,
            promotion.RetailerId,
            retailerName,
            promotion.Title,
            promotion.Terms,
            promotion.StatusAt(now).ToString(),
            promotion.DiscountType.ToString(),
            promotion.DiscountValue,
            promotion.Currency,
            promotion.StartsAt,
            promotion.EndsAt,
            promotion.MinimumQuantity,
            promotion.MemberOnly,
            promotion.Stackable,
            promotion.Products
                .Select(product =>
                {
                    var hasProduct = products.TryGetValue(product.CanonicalProductId, out var productRow);
                    var hasPrice = prices.TryGetValue(product.CanonicalProductId, out var priceRow);
                    return new PromotionProductView(
                        product.CanonicalProductId,
                        hasProduct ? productRow!.Name : "Unknown product",
                        hasProduct ? productRow!.Unit : "—",
                        hasPrice ? priceRow!.Price : null,
                        hasPrice ? priceRow!.Currency : promotion.Currency);
                })
                .ToArray(),
            promotion.UpdatedAt);

    private sealed record ProductRow(Guid Id, string Name, string Unit);

    private sealed record PriceRow(Guid CanonicalProductId, decimal Price, string Currency);
}

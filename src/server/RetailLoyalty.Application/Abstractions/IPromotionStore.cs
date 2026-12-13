using RetailLoyalty.Application.Promotions;
using RetailLoyalty.Domain.Promotions;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>
/// Promotion storage for one retailer tenant. Every read and write is scoped by the
/// retailer id that the application layer has already checked against the claims.
/// </summary>
public interface IPromotionStore
{
    Task<RetailerPromotionsView> ReadForRetailerAsync(
        Guid retailerId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>Returns null when the promotion is not in this retailer's tenant.</summary>
    Task<PromotionView?> ReadOneAsync(
        Guid retailerId,
        Guid promotionId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>Returns null when the promotion is not in this retailer's tenant.</summary>
    Task<Promotion?> FindAsync(
        Guid retailerId,
        Guid promotionId,
        CancellationToken cancellationToken);

    Task AddAsync(Promotion promotion, CancellationToken cancellationToken);

    Task SaveAsync(Promotion promotion, CancellationToken cancellationToken);
}

/// <summary>
/// Customer offers and savings, calculated from stored purchases, listings and live
/// promotions. All figures are for the signed-in customer only.
/// </summary>
public interface IOfferReader
{
    Task<IReadOnlyList<OfferView>> ReadOffersAsync(Guid customerId, CancellationToken cancellationToken);

    /// <summary>Returns null when no live or stored offer covers a product the customer bought.</summary>
    Task<OfferView?> ReadOfferAsync(
        Guid customerId,
        Guid promotionId,
        CancellationToken cancellationToken);

    Task<SavingsSummaryView> ReadSavingsAsync(Guid customerId, CancellationToken cancellationToken);
}

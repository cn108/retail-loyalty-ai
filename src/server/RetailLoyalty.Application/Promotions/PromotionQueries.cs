using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;

namespace RetailLoyalty.Application.Promotions;

/// <summary>The signed-in retailer's own promotions, with counts by state.</summary>
public sealed class GetRetailerPromotionsQuery(
    ICurrentUser currentUser,
    IPromotionStore store,
    IClock clock)
{
    public Task<RetailerPromotionsView> HandleAsync(Guid retailerId, CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);
        return store.ReadForRetailerAsync(retailerId, clock.UtcNow, cancellationToken);
    }
}

/// <summary>One promotion in the caller's tenant.</summary>
public sealed class GetRetailerPromotionQuery(
    ICurrentUser currentUser,
    IPromotionStore store,
    IClock clock)
{
    public async Task<PromotionView> HandleAsync(
        Guid retailerId,
        Guid promotionId,
        CancellationToken cancellationToken)
    {
        RetailerScope.Ensure(currentUser, retailerId);

        var promotion = await store
            .ReadOneAsync(retailerId, promotionId, clock.UtcNow, cancellationToken)
            .ConfigureAwait(false);

        return promotion
            ?? throw new NotFoundException("No promotion with that id belongs to this retailer.");
    }
}

/// <summary>Eligible offers for the signed-in customer, best saving first.</summary>
public sealed class GetOffersQuery(ICurrentUser currentUser, IOfferReader reader)
{
    public Task<IReadOnlyList<OfferView>> HandleAsync(CancellationToken cancellationToken) =>
        reader.ReadOffersAsync(CustomerScope.Ensure(currentUser), cancellationToken);
}

/// <summary>One offer with every eligibility reason, for a product the caller bought.</summary>
public sealed class GetOfferQuery(ICurrentUser currentUser, IOfferReader reader)
{
    public async Task<OfferView> HandleAsync(Guid promotionId, CancellationToken cancellationToken)
    {
        var offer = await reader
            .ReadOfferAsync(CustomerScope.Ensure(currentUser), promotionId, cancellationToken)
            .ConfigureAwait(false);

        return offer
            ?? throw new NotFoundException("No offer with that id covers a product you have bought.");
    }
}

/// <summary>The three savings measures, kept apart.</summary>
public sealed class GetSavingsSummaryQuery(ICurrentUser currentUser, IOfferReader reader)
{
    public Task<SavingsSummaryView> HandleAsync(CancellationToken cancellationToken) =>
        reader.ReadSavingsAsync(CustomerScope.Ensure(currentUser), cancellationToken);
}

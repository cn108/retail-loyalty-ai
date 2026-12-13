namespace RetailLoyalty.Domain.Promotions;

/// <summary>One canonical product a simulated promotion applies to.</summary>
public sealed class PromotionProduct
{
    private PromotionProduct()
    {
    }

    public Guid Id { get; private set; }

    public Guid PromotionId { get; private set; }

    public Guid CanonicalProductId { get; private set; }

    internal static PromotionProduct Create(Guid promotionId, Guid canonicalProductId)
    {
        if (promotionId == Guid.Empty)
        {
            throw new ArgumentException("A promotion product needs a promotion id.", nameof(promotionId));
        }

        if (canonicalProductId == Guid.Empty)
        {
            throw new ArgumentException(
                "A promotion product needs a canonical product id.",
                nameof(canonicalProductId));
        }

        return new PromotionProduct
        {
            Id = Guid.NewGuid(),
            PromotionId = promotionId,
            CanonicalProductId = canonicalProductId,
        };
    }
}

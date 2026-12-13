namespace RetailLoyalty.Domain.Insights;

/// <summary>
/// One purchase of one canonical product on one receipt. Several lines for the
/// same product on the same receipt collapse into one occurrence before analysis.
/// </summary>
public sealed record PurchaseOccurrence
{
    public PurchaseOccurrence(
        Guid purchaseId,
        Guid canonicalProductId,
        DateTimeOffset purchasedAt,
        int quantity,
        decimal unitPrice)
    {
        if (purchaseId == Guid.Empty)
        {
            throw new ArgumentException("An occurrence needs a purchase id.", nameof(purchaseId));
        }

        if (canonicalProductId == Guid.Empty)
        {
            throw new ArgumentException(
                "An occurrence needs a canonical product id.",
                nameof(canonicalProductId));
        }

        if (purchasedAt == default)
        {
            throw new ArgumentException(
                "An occurrence needs the time of the purchase.",
                nameof(purchasedAt));
        }

        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "An occurrence quantity is one or more.");
        }

        if (unitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "An occurrence price is zero or more.");
        }

        PurchaseId = purchaseId;
        CanonicalProductId = canonicalProductId;
        PurchasedAt = purchasedAt;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Guid PurchaseId { get; }

    public Guid CanonicalProductId { get; }

    public DateTimeOffset PurchasedAt { get; }

    public int Quantity { get; }

    public decimal UnitPrice { get; }
}

using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Domain.Purchases;

/// <summary>
/// One line on a synthetic purchase. The raw description is always kept; the
/// canonical product is filled only when the receipt line could be matched.
/// </summary>
public sealed class PurchaseItem
{
    private PurchaseItem()
    {
    }

    public Guid Id { get; private set; }

    public Guid PurchaseId { get; private set; }

    public string RawDescription { get; private set; } = string.Empty;

    /// <summary>GTIN from the receipt line, when the source supplied one.</summary>
    public string? Gtin { get; private set; }

    public Guid? CanonicalProductId { get; private set; }

    public int Quantity { get; private set; }

    /// <summary>Price for one unit, at four decimal places.</summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>Quantity times unit price, rounded to two decimal places.</summary>
    public decimal LineTotal { get; private set; }

    internal static PurchaseItem Create(
        Guid purchaseId,
        string rawDescription,
        string? gtin,
        Guid? canonicalProductId,
        int quantity,
        decimal unitPrice)
    {
        if (purchaseId == Guid.Empty)
        {
            throw new ArgumentException("A line needs a purchase id.", nameof(purchaseId));
        }

        var description = (rawDescription ?? string.Empty).Trim();
        if (description.Length is 0 or > 200)
        {
            throw new ArgumentException(
                "A line needs a raw description of 1 to 200 characters.",
                nameof(rawDescription));
        }

        if (quantity is < 1 or > 999)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "A line quantity must be between 1 and 999.");
        }

        if (unitPrice < 0 || decimal.Round(unitPrice, 4) != unitPrice)
        {
            throw new ArgumentOutOfRangeException(
                nameof(unitPrice),
                "A unit price must be zero or more and must use at most four decimal places.");
        }

        var trimmedGtin = string.IsNullOrWhiteSpace(gtin) ? null : gtin.Trim();
        if (trimmedGtin is not null && !GtinRules.IsValid(trimmedGtin))
        {
            throw new ArgumentException("A receipt GTIN must have a valid check digit.", nameof(gtin));
        }

        if (canonicalProductId == Guid.Empty)
        {
            throw new ArgumentException(
                "A line canonical product id cannot be empty.",
                nameof(canonicalProductId));
        }

        return new PurchaseItem
        {
            Id = Guid.NewGuid(),
            PurchaseId = purchaseId,
            RawDescription = description,
            Gtin = trimmedGtin,
            CanonicalProductId = canonicalProductId,
            Quantity = quantity,
            UnitPrice = unitPrice,
            LineTotal = decimal.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero),
        };
    }
}

using RetailLoyalty.Domain.Retailers;

namespace RetailLoyalty.Domain.Purchases;

/// <summary>
/// One synthetic purchase by one customer at one retailer. The external reference
/// plus the customer is the duplicate key: importing the same purchase twice must
/// not create a second row. Nothing here is a real transaction or payment.
/// </summary>
public sealed class Purchase
{
    private readonly List<PurchaseItem> _items = [];

    private Purchase()
    {
    }

    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid RetailerId { get; private set; }

    public Guid? StoreId { get; private set; }

    public string ExternalReference { get; private set; } = string.Empty;

    public string Currency { get; private set; } = string.Empty;

    public DateTimeOffset OccurredAt { get; private set; }

    public string SourceLabel { get; private set; } = string.Empty;

    public DateTimeOffset ImportedAt { get; private set; }

    /// <summary>Sum of the line totals, at two decimal places (ADR-009 rounding).</summary>
    public decimal Total { get; private set; }

    public IReadOnlyList<PurchaseItem> Items => _items;

    public static Purchase Create(
        Guid customerId,
        Guid retailerId,
        Guid? storeId,
        string externalReference,
        string currency,
        DateTimeOffset occurredAt,
        string sourceLabel,
        DateTimeOffset importedAt)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("A purchase needs a customer id.", nameof(customerId));
        }

        if (retailerId == Guid.Empty)
        {
            throw new ArgumentException("A purchase needs a retailer id.", nameof(retailerId));
        }

        if (storeId == Guid.Empty)
        {
            throw new ArgumentException("A purchase store id cannot be empty.", nameof(storeId));
        }

        var reference = (externalReference ?? string.Empty).Trim();
        if (reference.Length is 0 or > 100)
        {
            throw new ArgumentException(
                "A purchase needs an external reference of 1 to 100 characters.",
                nameof(externalReference));
        }

        if (currency is null || currency.Length != 3 || !currency.All(char.IsAsciiLetterUpper))
        {
            throw new ArgumentException("A currency must be a three-letter upper-case ISO 4217 code.", nameof(currency));
        }

        if (occurredAt == default)
        {
            throw new ArgumentException("A purchase needs the time it happened.", nameof(occurredAt));
        }

        if (importedAt < occurredAt)
        {
            throw new ArgumentException("A purchase cannot be imported before it happened.", nameof(importedAt));
        }

        var source = (sourceLabel ?? string.Empty).Trim();
        if (source.Length is 0 or > 120)
        {
            throw new ArgumentException("A purchase needs a source label of 1 to 120 characters.", nameof(sourceLabel));
        }

        return new Purchase
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            RetailerId = retailerId,
            StoreId = storeId,
            ExternalReference = reference,
            Currency = currency,
            OccurredAt = occurredAt,
            SourceLabel = source,
            ImportedAt = importedAt,
        };
    }

    /// <summary>
    /// Adds a line. A line with no canonical product keeps its raw description, so
    /// an unresolved row is stored rather than dropped (REQ-DAT-003).
    /// </summary>
    public PurchaseItem AddItem(
        string rawDescription,
        string? gtin,
        Guid? canonicalProductId,
        int quantity,
        decimal unitPrice)
    {
        var item = PurchaseItem.Create(Id, rawDescription, gtin, canonicalProductId, quantity, unitPrice);
        _items.Add(item);
        Total = decimal.Round(_items.Sum(line => line.LineTotal), 2, MidpointRounding.AwayFromZero);
        return item;
    }

    /// <summary>A purchase with no lines is not a purchase.</summary>
    public bool HasItems => _items.Count > 0;
}

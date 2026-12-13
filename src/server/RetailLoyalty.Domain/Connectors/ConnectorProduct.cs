namespace RetailLoyalty.Domain.Connectors;

/// <summary>
/// One product listing as a retailer publishes it. Prices are decimal with an ISO
/// 4217 currency. The source label and timestamp make the simulated origin visible
/// (REQ-PRD-001).
/// </summary>
public sealed record ConnectorProduct
{
    private ConnectorProduct()
    {
    }

    public string Gtin { get; private init; } = string.Empty;

    public string Name { get; private init; } = string.Empty;

    public string Brand { get; private init; } = string.Empty;

    public string Category { get; private init; } = string.Empty;

    /// <summary>The pack size or unit, for example "500 g" or "6 pack".</summary>
    public string Unit { get; private init; } = string.Empty;

    public decimal Price { get; private init; }

    public string Currency { get; private init; } = string.Empty;

    public string SourceLabel { get; private init; } = string.Empty;

    public DateTimeOffset SourceTimestamp { get; private init; }

    public static ConnectorProduct Create(
        string gtin,
        string name,
        string brand,
        string category,
        string unit,
        decimal price,
        string currency,
        string sourceLabel,
        DateTimeOffset sourceTimestamp)
    {
        if (!GtinRules.IsValid(gtin))
        {
            throw new ArgumentException(
                "A product GTIN must have 8, 12, 13 or 14 digits and a valid check digit.",
                nameof(gtin));
        }

        var trimmedName = (name ?? string.Empty).Trim();
        if (trimmedName.Length is 0 or > 200)
        {
            throw new ArgumentException(
                "A product name must be between 1 and 200 characters.",
                nameof(name));
        }

        var trimmedBrand = (brand ?? string.Empty).Trim();
        if (trimmedBrand.Length is 0 or > 120)
        {
            throw new ArgumentException(
                "A product brand must be between 1 and 120 characters.",
                nameof(brand));
        }

        var trimmedCategory = (category ?? string.Empty).Trim();
        if (trimmedCategory.Length is 0 or > 80)
        {
            throw new ArgumentException(
                "A product category must be between 1 and 80 characters.",
                nameof(category));
        }

        var trimmedUnit = (unit ?? string.Empty).Trim();
        if (trimmedUnit.Length is 0 or > 40)
        {
            throw new ArgumentException(
                "A product unit must be between 1 and 40 characters.",
                nameof(unit));
        }

        if (price < 0 || decimal.Round(price, 2) != price)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                "A price must be zero or more and must use at most two decimal places.");
        }

        if (!IsCurrencyCode(currency))
        {
            throw new ArgumentException(
                "A currency must be a three-letter upper-case ISO 4217 code.",
                nameof(currency));
        }

        var trimmedLabel = (sourceLabel ?? string.Empty).Trim();
        if (trimmedLabel.Length is 0 or > 120)
        {
            throw new ArgumentException(
                "A source label must be between 1 and 120 characters.",
                nameof(sourceLabel));
        }

        if (sourceTimestamp == default)
        {
            throw new ArgumentException(
                "A source timestamp is required.",
                nameof(sourceTimestamp));
        }

        return new ConnectorProduct
        {
            Gtin = gtin,
            Name = trimmedName,
            Brand = trimmedBrand,
            Category = trimmedCategory,
            Unit = trimmedUnit,
            Price = price,
            Currency = currency,
            SourceLabel = trimmedLabel,
            SourceTimestamp = sourceTimestamp,
        };
    }

    private static bool IsCurrencyCode(string? currency)
    {
        if (currency is null || currency.Length != 3)
        {
            return false;
        }

        foreach (var character in currency)
        {
            if (!char.IsAsciiLetterUpper(character))
            {
                return false;
            }
        }

        return true;
    }
}

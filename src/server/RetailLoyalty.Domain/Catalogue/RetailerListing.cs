using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Domain.Catalogue;

/// <summary>
/// One product as a retailer currently lists it, linked to a canonical product with
/// a traceable match method and a confidence. A refresh updates the same row, so a
/// listing does not duplicate on every import.
/// </summary>
public sealed class RetailerListing
{
    private RetailerListing()
    {
    }

    public Guid Id { get; private set; }

    public Guid RetailerId { get; private set; }

    public string Gtin { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Brand { get; private set; } = string.Empty;

    public string Category { get; private set; } = string.Empty;

    public string Unit { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public MatchMethod MatchMethod { get; private set; }

    public int MatchConfidence { get; private set; }

    public MatchState MatchState { get; private set; }

    public Guid CanonicalProductId { get; private set; }

    public string SourceLabel { get; private set; } = string.Empty;

    public DateTimeOffset SourceTimestamp { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public static RetailerListing Create(
        Guid retailerId,
        string gtin,
        string name,
        string brand,
        string category,
        string unit,
        decimal price,
        string currency,
        string sourceLabel,
        DateTimeOffset sourceTimestamp,
        DateTimeOffset now)
    {
        if (retailerId == Guid.Empty)
        {
            throw new ArgumentException("A listing needs a retailer id.", nameof(retailerId));
        }

        if (!GtinRules.IsValid(gtin))
        {
            throw new ArgumentException("A listing needs a GTIN with a valid check digit.", nameof(gtin));
        }

        var listing = new RetailerListing
        {
            Id = Guid.NewGuid(),
            RetailerId = retailerId,
            Gtin = gtin,
            CreatedAt = now,
        };

        listing.ApplyCore(name, brand, category, unit, price, currency, sourceLabel, sourceTimestamp, now);
        return listing;
    }

    /// <summary>
    /// Updates the retailer's current values and records the match. Matching is
    /// decided before this call; this method only stores the decision.
    /// </summary>
    public void ApplyMatch(Guid canonicalProductId, MatchDecision decision, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(decision);

        if (canonicalProductId == Guid.Empty)
        {
            throw new ArgumentException("A listing needs a canonical product id.", nameof(canonicalProductId));
        }

        if (decision.Confidence is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(decision),
                "A match confidence must be between 0 and 100.");
        }

        CanonicalProductId = canonicalProductId;
        MatchMethod = decision.Method;
        MatchConfidence = decision.Confidence;
        MatchState = decision.State;
        UpdatedAt = now;
    }

    /// <summary>Updates the values a refresh may change: name, unit, price and source.</summary>
    public void RefreshValues(
        string name,
        string brand,
        string category,
        string unit,
        decimal price,
        string currency,
        string sourceLabel,
        DateTimeOffset sourceTimestamp,
        DateTimeOffset now)
    {
        ApplyCore(name, brand, category, unit, price, currency, sourceLabel, sourceTimestamp, now);
        UpdatedAt = now;
    }

    private void ApplyCore(
        string name,
        string brand,
        string category,
        string unit,
        decimal price,
        string currency,
        string sourceLabel,
        DateTimeOffset sourceTimestamp,
        DateTimeOffset now)
    {
        Name = Required(name, 200, "product name");
        Brand = Required(brand, 120, "brand");
        Category = Required(category, 80, "category");
        Unit = Required(unit, 40, "unit");

        if (price < 0 || decimal.Round(price, 2) != price)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                "A price must be zero or more and must use at most two decimal places.");
        }

        if (currency is null || currency.Length != 3 || !currency.All(char.IsAsciiLetterUpper))
        {
            throw new ArgumentException("A currency must be a three-letter upper-case ISO 4217 code.", nameof(currency));
        }

        if (sourceTimestamp == default)
        {
            throw new ArgumentException("A listing needs a source timestamp.", nameof(sourceTimestamp));
        }

        if (now == default)
        {
            throw new ArgumentException("A listing needs an update time.", nameof(now));
        }

        Price = price;
        Currency = currency;
        SourceLabel = Required(sourceLabel, 120, "source label");
        SourceTimestamp = sourceTimestamp;
    }

    private static string Required(string? value, int maxLength, string field)
    {
        var trimmed = (value ?? string.Empty).Trim();
        if (trimmed.Length is 0 || trimmed.Length > maxLength)
        {
            throw new ArgumentException(
                $"A {field} must be between 1 and {maxLength} characters.",
                field);
        }

        return trimmed;
    }
}

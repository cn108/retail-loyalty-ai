using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Domain.Catalogue;

/// <summary>
/// The platform's own product record. Identity is the GTIN, so two retailers that
/// list the same GTIN point at the same canonical product.
/// </summary>
public sealed class CanonicalProduct
{
    private CanonicalProduct()
    {
    }

    public Guid Id { get; private set; }

    public string Gtin { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Brand { get; private set; } = string.Empty;

    public string Category { get; private set; } = string.Empty;

    public string Unit { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public static CanonicalProduct Create(
        string gtin,
        string name,
        string brand,
        string category,
        string unit,
        DateTimeOffset now)
    {
        if (!GtinRules.IsValid(gtin))
        {
            throw new ArgumentException(
                "A canonical product needs a GTIN with a valid check digit.",
                nameof(gtin));
        }

        var trimmedName = Required(name, 200, "name");
        var trimmedBrand = Required(brand, 120, "brand");
        var trimmedCategory = Required(category, 80, "category");
        var trimmedUnit = Required(unit, 40, "unit");

        if (now == default)
        {
            throw new ArgumentException("A canonical product needs a creation time.", nameof(now));
        }

        return new CanonicalProduct
        {
            Id = Guid.NewGuid(),
            Gtin = gtin,
            Name = trimmedName,
            Brand = trimmedBrand,
            Category = trimmedCategory,
            Unit = trimmedUnit,
            CreatedAt = now,
        };
    }

    internal static string Required(string? value, int maxLength, string field)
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

namespace RetailLoyalty.Domain.Catalogue;

/// <summary>
/// How a retailer listing was linked to a canonical product. Name similarity is
/// not a method here: it never merges products on its own (ADR-007).
/// </summary>
public enum MatchMethod
{
    /// <summary>The GTIN was new, so the canonical product was created from it.</summary>
    GtinNew,

    /// <summary>The GTIN already belonged to a canonical product.</summary>
    GtinExact,
}

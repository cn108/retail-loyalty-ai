namespace RetailLoyalty.Domain.Catalogue;

/// <summary>The match decision for one listing: method, confidence and review state.</summary>
public sealed record MatchDecision(MatchMethod Method, int Confidence, MatchState State);

/// <summary>
/// GTIN-first matching (ADR-007). A GTIN decides the product. Brand or pack size
/// differences lower the confidence and send the listing to review; they never
/// create a second canonical product and are never hidden.
/// </summary>
public static class ProductMatching
{
    public const int ExactConfidence = 100;
    public const int ReviewConfidence = 75;

    public static MatchDecision Evaluate(CanonicalProduct? existing, string brand, string unit)
    {
        if (existing is null)
        {
            return new MatchDecision(MatchMethod.GtinNew, ExactConfidence, MatchState.Matched);
        }

        var sameBrand = string.Equals(
            existing.Brand,
            (brand ?? string.Empty).Trim(),
            StringComparison.OrdinalIgnoreCase);
        var sameUnit = string.Equals(
            existing.Unit,
            (unit ?? string.Empty).Trim(),
            StringComparison.OrdinalIgnoreCase);

        return sameBrand && sameUnit
            ? new MatchDecision(MatchMethod.GtinExact, ExactConfidence, MatchState.Matched)
            : new MatchDecision(MatchMethod.GtinExact, ReviewConfidence, MatchState.NeedsReview);
    }
}

using RetailLoyalty.Domain.Catalogue;

namespace RetailLoyalty.Domain.Tests;

/// <summary>
/// GTIN-first matching (ADR-007). A GTIN decides the product; brand or unit
/// differences send the listing to review and are never merged silently.
/// </summary>
public sealed class ProductMatchingTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_new_gtin_creates_the_canonical_product()
    {
        var decision = ProductMatching.Evaluate(null, "Harbour Mill", "1 kg");

        Assert.Equal(MatchMethod.GtinNew, decision.Method);
        Assert.Equal(100, decision.Confidence);
        Assert.Equal(MatchState.Matched, decision.State);
    }

    [Fact]
    public void Same_brand_and_unit_matches_exactly()
    {
        var existing = ExistingProduct(brand: "Harbour Mill", unit: "1 kg");

        var decision = ProductMatching.Evaluate(existing, " harbour mill ", "1 KG");

        Assert.Equal(MatchMethod.GtinExact, decision.Method);
        Assert.Equal(100, decision.Confidence);
        Assert.Equal(MatchState.Matched, decision.State);
    }

    [Fact]
    public void A_different_unit_needs_review_and_is_not_merged()
    {
        var existing = ExistingProduct(brand: "Harbour Mill", unit: "750 g");

        var decision = ProductMatching.Evaluate(existing, "Harbour Mill", "1 kg");

        Assert.Equal(MatchMethod.GtinExact, decision.Method);
        Assert.Equal(75, decision.Confidence);
        Assert.Equal(MatchState.NeedsReview, decision.State);
    }

    [Fact]
    public void A_different_brand_needs_review()
    {
        var existing = ExistingProduct(brand: "Harbour Mill", unit: "1 kg");

        var decision = ProductMatching.Evaluate(existing, "Orchard Gold", "1 kg");

        Assert.Equal(MatchMethod.GtinExact, decision.Method);
        Assert.Equal(75, decision.Confidence);
        Assert.Equal(MatchState.NeedsReview, decision.State);
    }

    [Fact]
    public void A_name_difference_alone_does_not_change_the_match()
    {
        var existing = ExistingProduct(brand: "Harbour Mill", unit: "1 kg");

        // The name is not used for matching; the GTIN already decided the product.
        var decision = ProductMatching.Evaluate(existing, "Harbour Mill", "1 kg");

        Assert.Equal(MatchState.Matched, decision.State);
    }

    [Fact]
    public void Confidence_values_are_in_the_expected_range()
    {
        Assert.InRange(ProductMatching.ExactConfidence, 0, 100);
        Assert.InRange(ProductMatching.ReviewConfidence, 0, 100);
        Assert.True(ProductMatching.ReviewConfidence < ProductMatching.ExactConfidence);
    }

    private static CanonicalProduct ExistingProduct(string brand, string unit) =>
        CanonicalProduct.Create(
            "5060000000016",
            "Harbour Mill Porridge Oats",
            brand,
            "Breakfast",
            unit,
            Now);
}

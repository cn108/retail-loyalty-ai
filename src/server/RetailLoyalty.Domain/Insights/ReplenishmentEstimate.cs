namespace RetailLoyalty.Domain.Insights;

/// <summary>
/// What the calculator found for one product. When <see cref="HasSufficientHistory"/>
/// is false, every date is null: the demo says "insufficient history" rather than
/// inventing a schedule.
/// </summary>
public sealed record ReplenishmentEstimate(
    bool HasSufficientHistory,
    InsightConfidence Confidence,
    ReplenishmentStatus Status,
    int PurchaseCount,
    int IntervalCount,
    int? MedianIntervalDays,
    int? VariabilityDays,
    int? TypicalQuantity,
    DateTimeOffset? LastPurchasedAt,
    DateTimeOffset? WindowStart,
    DateTimeOffset? WindowEnd,
    IReadOnlyList<InsightReasonCode> Reasons)
{
    /// <summary>An estimate with no prediction, only the reason it is missing.</summary>
    public static ReplenishmentEstimate Insufficient(
        int purchaseCount,
        int intervalCount,
        IReadOnlyList<InsightReasonCode> reasons) =>
        new(
            HasSufficientHistory: false,
            Confidence: InsightConfidence.Insufficient,
            Status: ReplenishmentStatus.InsufficientHistory,
            PurchaseCount: purchaseCount,
            IntervalCount: intervalCount,
            MedianIntervalDays: null,
            VariabilityDays: null,
            TypicalQuantity: null,
            LastPurchasedAt: null,
            WindowStart: null,
            WindowEnd: null,
            Reasons: reasons);
}

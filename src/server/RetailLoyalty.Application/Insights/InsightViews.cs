using RetailLoyalty.Domain.Insights;

namespace RetailLoyalty.Application.Insights;

/// <summary>One explanation code with the sentence the UI shows.</summary>
public sealed record InsightReasonView(string Code, string Text);

/// <summary>
/// One product's repeat-purchase frequency. This is an observed count and median,
/// not a prediction, so it is shown for any product with history.
/// </summary>
public sealed record RepeatPurchaseView(
    Guid CanonicalProductId,
    string ProductName,
    string Brand,
    string Unit,
    string Currency,
    int PurchaseCount,
    int IntervalCount,
    int? MedianIntervalDays,
    int? TypicalQuantity,
    decimal TotalSpend,
    DateTimeOffset? LastPurchasedAt,
    string CalculationVersion);

/// <summary>
/// One replenishment suggestion. When <paramref name="HasSufficientHistory"/> is
/// false the dates are null and the reasons say what is missing.
/// </summary>
public sealed record ReplenishmentView(
    Guid CanonicalProductId,
    string ProductName,
    string Brand,
    string Unit,
    string Currency,
    int PurchaseCount,
    int IntervalCount,
    int? MedianIntervalDays,
    int? VariabilityDays,
    int? TypicalQuantity,
    DateTimeOffset? LastPurchasedAt,
    DateTimeOffset? WindowStart,
    DateTimeOffset? WindowEnd,
    ReplenishmentStatus Status,
    InsightConfidence Confidence,
    bool HasSufficientHistory,
    bool Dismissed,
    IReadOnlyList<InsightReasonView> Reasons,
    string CalculationVersion,
    DateTimeOffset CalculatedAt);

/// <summary>Counts and the three nearest suggestions for the customer overview.</summary>
public sealed record InsightsSummaryView(
    int ProductsWithHistory,
    int RepeatPurchases,
    int DueNow,
    int Overdue,
    int InsufficientHistory,
    int Dismissed,
    IReadOnlyList<ReplenishmentView> NextUp,
    string CalculationVersion,
    DateTimeOffset CalculatedAt);

/// <summary>Plain sentences for falsifiable reasons. No AI writes these.</summary>
public static class InsightReasonText
{
    public static string For(InsightReasonCode code) => code switch
    {
        InsightReasonCode.MinimumPurchasesMet => "Three or more purchases in the window.",
        InsightReasonCode.MinimumIntervalsMet => "Two or more gaps measured between purchases.",
        InsightReasonCode.TooFewPurchases => "Fewer than three purchases in the window, so no date is predicted.",
        InsightReasonCode.TooFewIntervals => "Fewer than two gaps between purchases, so no date is predicted.",
        InsightReasonCode.OutsideWindow => "Older purchases outside the window are not used.",
        InsightReasonCode.IrregularIntervals => "The gaps vary a lot, so confidence is lower.",
        InsightReasonCode.LongGap => "One gap is more than twice the usual gap.",
        InsightReasonCode.Overdue => "The predicted window has passed.",
        InsightReasonCode.DueNow => "The predicted window includes today.",
        InsightReasonCode.DueSoon => "The predicted window is still ahead.",
        _ => "No explanation is recorded for this code.",
    };

    public static IReadOnlyList<InsightReasonView> Describe(IEnumerable<InsightReasonCode> codes) =>
        codes.Select(code => new InsightReasonView(code.ToString(), For(code))).ToArray();
}

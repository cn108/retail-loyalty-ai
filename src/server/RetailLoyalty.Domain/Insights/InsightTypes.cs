namespace RetailLoyalty.Domain.Insights;

/// <summary>
/// How much trust the demo puts in a replenishment estimate. It comes from the
/// number of measured gaps and how much they vary, never from language model text.
/// </summary>
public enum InsightConfidence
{
    /// <summary>Not enough history. No prediction is made.</summary>
    Insufficient,

    /// <summary>Enough for a prediction, but the gaps vary a lot or the sample is small.</summary>
    Low,

    /// <summary>Three or more gaps that are fairly steady.</summary>
    Medium,

    /// <summary>Four or more gaps that vary by a quarter or less of the median.</summary>
    High,
}

/// <summary>Where the predicted need sits compared with the day of the analysis.</summary>
public enum ReplenishmentStatus
{
    /// <summary>Fewer than three purchases or two gaps. Nothing is predicted.</summary>
    InsufficientHistory,

    /// <summary>The predicted window starts after the day of the analysis.</summary>
    Upcoming,

    /// <summary>The day of the analysis is inside the predicted window.</summary>
    Due,

    /// <summary>The predicted window ended before the day of the analysis.</summary>
    Overdue,
}

/// <summary>
/// Why an estimate looks the way it does. The API sends the code and a plain
/// sentence, so a client shows the same reason the calculator used.
/// </summary>
public enum InsightReasonCode
{
    MinimumPurchasesMet,
    MinimumIntervalsMet,
    TooFewPurchases,
    TooFewIntervals,
    OutsideWindow,
    IrregularIntervals,
    LongGap,
    Overdue,
    DueNow,
    DueSoon,
}

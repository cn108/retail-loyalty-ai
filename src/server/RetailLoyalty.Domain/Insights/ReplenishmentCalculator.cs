namespace RetailLoyalty.Domain.Insights;

/// <summary>
/// Deterministic repeat-purchase analysis: median gap, how much the gaps vary,
/// confidence, and a predicted window. Same input, same output, no AI, no clock
/// except the day passed in. Rules follow master spec section 4.5.
/// </summary>
public static class ReplenishmentCalculator
{
    /// <summary>Stored with every result so a later change is traceable.</summary>
    public const string CalculationVersion = "replenishment-1.0.0";

    /// <summary>Confidence needs four or more gaps that vary by this share or less.</summary>
    private const double HighConfidenceVariationPercent = 25;

    /// <summary>Medium confidence needs three or more gaps that vary by this share or less.</summary>
    private const double MediumConfidenceVariationPercent = 40;

    /// <summary>The window is never narrower than this many days either side of the median.</summary>
    private const int MinimumWindowSpreadDays = 2;

    public static ReplenishmentEstimate Calculate(
        IReadOnlyList<PurchaseOccurrence> occurrences,
        DateTimeOffset asOf,
        ReplenishmentSettings? settings = null)
    {
        ArgumentNullException.ThrowIfNull(occurrences);

        if (asOf == default)
        {
            throw new ArgumentException("An estimate needs the day of the analysis.", nameof(asOf));
        }

        settings ??= ReplenishmentSettings.Default;

        // Several lines for one product on one receipt are one shopping event.
        var purchases = occurrences
            .GroupBy(occurrence => occurrence.PurchaseId)
            .Select(group => new
            {
                PurchasedAt = group.Min(occurrence => occurrence.PurchasedAt),
                Quantity = group.Sum(occurrence => occurrence.Quantity),
            })
            .OrderBy(row => row.PurchasedAt)
            .ToArray();

        var windowStart = asOf.AddDays(-settings.WindowDays);
        var inside = purchases
            .Where(row => row.PurchasedAt <= asOf && row.PurchasedAt >= windowStart)
            .ToArray();
        var ignored = purchases.Length - inside.Length;

        // One shopping event per UTC day, so a second trip on the same day is not
        // counted as a second purchase.
        var dates = inside
            .Select(row => DateOnly.FromDateTime(row.PurchasedAt.UtcDateTime))
            .Distinct()
            .OrderBy(date => date)
            .ToArray();

        var reasons = new List<InsightReasonCode>();

        if (dates.Length < ReplenishmentSettings.MinimumPurchases)
        {
            reasons.Add(InsightReasonCode.TooFewPurchases);
            if (ignored > 0)
            {
                reasons.Add(InsightReasonCode.OutsideWindow);
            }

            return ReplenishmentEstimate.Insufficient(dates.Length, 0, reasons);
        }

        reasons.Add(InsightReasonCode.MinimumPurchasesMet);

        var intervals = new int[dates.Length - 1];
        for (var index = 1; index < dates.Length; index++)
        {
            intervals[index - 1] = dates[index].DayNumber - dates[index - 1].DayNumber;
        }

        if (intervals.Length < ReplenishmentSettings.MinimumIntervals)
        {
            reasons.Add(InsightReasonCode.TooFewIntervals);
            return ReplenishmentEstimate.Insufficient(dates.Length, intervals.Length, reasons);
        }

        reasons.Add(InsightReasonCode.MinimumIntervalsMet);

        var medianInterval = Median(intervals);
        var variability = Median(
            intervals.Select(interval => Math.Abs(interval - medianInterval)).ToArray());

        var variationPercent = medianInterval == 0
            ? 100
            : variability * 100.0 / medianInterval;

        var confidence = intervals.Length >= 4 && variationPercent <= HighConfidenceVariationPercent
            ? InsightConfidence.High
            : intervals.Length >= 3 && variationPercent <= MediumConfidenceVariationPercent
                ? InsightConfidence.Medium
                : InsightConfidence.Low;

        if (variationPercent > MediumConfidenceVariationPercent)
        {
            reasons.Add(InsightReasonCode.IrregularIntervals);
        }

        if (intervals.Max() > medianInterval * 2)
        {
            reasons.Add(InsightReasonCode.LongGap);
        }

        // A steady product gets a narrow window; an uneven one gets a wider window.
        var spread = Math.Max(MinimumWindowSpreadDays, variability);
        var predicted = dates[^1].AddDays(medianInterval);
        var windowFrom = predicted.AddDays(-spread);
        var windowTo = predicted.AddDays(spread);

        var today = DateOnly.FromDateTime(asOf.UtcDateTime);
        var status = today > windowTo
            ? ReplenishmentStatus.Overdue
            : today >= windowFrom
                ? ReplenishmentStatus.Due
                : ReplenishmentStatus.Upcoming;

        reasons.Add(status switch
        {
            ReplenishmentStatus.Overdue => InsightReasonCode.Overdue,
            ReplenishmentStatus.Due => InsightReasonCode.DueNow,
            _ => InsightReasonCode.DueSoon,
        });

        return new ReplenishmentEstimate(
            HasSufficientHistory: true,
            Confidence: confidence,
            Status: status,
            PurchaseCount: dates.Length,
            IntervalCount: intervals.Length,
            MedianIntervalDays: medianInterval,
            VariabilityDays: variability,
            TypicalQuantity: Median(inside.Select(row => row.Quantity).ToArray()),
            LastPurchasedAt: inside[^1].PurchasedAt,
            WindowStart: StartOfDay(windowFrom),
            WindowEnd: EndOfDay(windowTo),
            Reasons: reasons);
    }

    /// <summary>Middle value, or the mean of the two middle values rounded away from zero.</summary>
    private static int Median(int[] values)
    {
        if (values.Length == 0)
        {
            throw new ArgumentException("A median needs at least one value.", nameof(values));
        }

        var ordered = values.Order().ToArray();
        var middle = ordered.Length / 2;

        return ordered.Length % 2 == 1
            ? ordered[middle]
            : (int)Math.Round(
                (ordered[middle - 1] + ordered[middle]) / 2m,
                0,
                MidpointRounding.AwayFromZero);
    }

    private static DateTimeOffset StartOfDay(DateOnly date) =>
        new(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);

    private static DateTimeOffset EndOfDay(DateOnly date) =>
        new(date.ToDateTime(new TimeOnly(23, 59, 59)), TimeSpan.Zero);
}

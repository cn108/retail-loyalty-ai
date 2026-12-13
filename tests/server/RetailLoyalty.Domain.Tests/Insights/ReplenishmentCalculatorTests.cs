using RetailLoyalty.Domain.Insights;

namespace RetailLoyalty.Domain.Tests.Insights;

/// <summary>
/// Fixed datasets for the repeat-purchase rules: steady rhythms, uneven rhythms,
/// too little history, old purchases outside the window, same-day trips, overdue
/// products and the settings limits. Every expected value is written by hand.
/// </summary>
public sealed class ReplenishmentCalculatorTests
{
    private static readonly Guid ProductId = Guid.Parse("aaaaaaaa-1111-4111-8111-111111111111");

    private static DateTimeOffset Day(int month, int day) =>
        new(2026, month, day, 10, 0, 0, TimeSpan.Zero);

    private static PurchaseOccurrence Buy(
        DateTimeOffset at,
        int quantity = 1,
        Guid? purchaseId = null) =>
        new(purchaseId ?? Guid.NewGuid(), ProductId, at, quantity, 1.20m);

    [Fact]
    public void Weekly_purchases_give_a_high_confidence_weekly_window()
    {
        PurchaseOccurrence[] occurrences =
        [
            Buy(Day(10, 1)),
            Buy(Day(10, 8)),
            Buy(Day(10, 15)),
            Buy(Day(10, 22)),
            Buy(Day(10, 29)),
            Buy(Day(11, 5)),
        ];

        var estimate = ReplenishmentCalculator.Calculate(occurrences, Day(11, 10));

        Assert.True(estimate.HasSufficientHistory);
        Assert.Equal(InsightConfidence.High, estimate.Confidence);
        Assert.Equal(ReplenishmentStatus.Due, estimate.Status);
        Assert.Equal(6, estimate.PurchaseCount);
        Assert.Equal(5, estimate.IntervalCount);
        Assert.Equal(7, estimate.MedianIntervalDays);
        Assert.Equal(0, estimate.VariabilityDays);
        Assert.Equal(1, estimate.TypicalQuantity);
        Assert.Equal(Day(11, 5), estimate.LastPurchasedAt);

        // Six purchases, one every seven days: the last gap ends on 12 November,
        // and a steady product gets the minimum two-day spread.
        Assert.Equal(new DateTimeOffset(2026, 11, 10, 0, 0, 0, TimeSpan.Zero), estimate.WindowStart);
        Assert.Equal(new DateTimeOffset(2026, 11, 14, 23, 59, 59, TimeSpan.Zero), estimate.WindowEnd);

        Assert.Contains(InsightReasonCode.MinimumPurchasesMet, estimate.Reasons);
        Assert.Contains(InsightReasonCode.MinimumIntervalsMet, estimate.Reasons);
        Assert.Contains(InsightReasonCode.DueNow, estimate.Reasons);
        Assert.DoesNotContain(InsightReasonCode.IrregularIntervals, estimate.Reasons);
    }

    [Fact]
    public void An_uneven_rhythm_lowers_confidence_and_adds_a_reason()
    {
        // Gaps of 5, 20, 5 and 20 days: median 12.5 rounds away from zero to 13,
        // the median deviation is 8, so the rhythm varies by more than 40%.
        PurchaseOccurrence[] occurrences =
        [
            Buy(Day(10, 1)),
            Buy(Day(10, 6)),
            Buy(Day(10, 26)),
            Buy(Day(10, 31)),
            Buy(Day(11, 20)),
        ];

        var estimate = ReplenishmentCalculator.Calculate(occurrences, Day(11, 21));

        Assert.True(estimate.HasSufficientHistory);
        Assert.Equal(InsightConfidence.Low, estimate.Confidence);
        Assert.Equal(13, estimate.MedianIntervalDays);
        Assert.Equal(8, estimate.VariabilityDays);
        Assert.Contains(InsightReasonCode.IrregularIntervals, estimate.Reasons);
    }

    [Fact]
    public void Three_monthly_purchases_are_enough_but_only_low_confidence()
    {
        PurchaseOccurrence[] occurrences =
        [
            Buy(Day(9, 1)),
            Buy(Day(9, 29)),
            Buy(Day(10, 27)),
        ];

        var estimate = ReplenishmentCalculator.Calculate(occurrences, Day(10, 28));

        Assert.True(estimate.HasSufficientHistory);
        Assert.Equal(InsightConfidence.Low, estimate.Confidence);
        Assert.Equal(28, estimate.MedianIntervalDays);
        Assert.Equal(2, estimate.IntervalCount);
    }

    [Fact]
    public void Two_purchases_are_not_enough_for_a_prediction()
    {
        PurchaseOccurrence[] occurrences =
        [
            Buy(Day(11, 1)),
            Buy(Day(11, 8)),
        ];

        var estimate = ReplenishmentCalculator.Calculate(occurrences, Day(11, 10));

        Assert.False(estimate.HasSufficientHistory);
        Assert.Equal(InsightConfidence.Insufficient, estimate.Confidence);
        Assert.Equal(ReplenishmentStatus.InsufficientHistory, estimate.Status);
        Assert.Equal(2, estimate.PurchaseCount);
        Assert.Null(estimate.MedianIntervalDays);
        Assert.Null(estimate.WindowStart);
        Assert.Null(estimate.WindowEnd);
        Assert.Null(estimate.TypicalQuantity);
        Assert.Contains(InsightReasonCode.TooFewPurchases, estimate.Reasons);
    }

    [Fact]
    public void Purchases_outside_the_window_are_ignored_and_reported()
    {
        PurchaseOccurrence[] occurrences =
        [
            Buy(Day(4, 1)),
            Buy(Day(11, 1)),
            Buy(Day(11, 8)),
        ];

        var estimate = ReplenishmentCalculator.Calculate(occurrences, Day(11, 10));

        Assert.False(estimate.HasSufficientHistory);
        Assert.Equal(2, estimate.PurchaseCount);
        Assert.Contains(InsightReasonCode.OutsideWindow, estimate.Reasons);
    }

    [Fact]
    public void Two_lines_of_the_same_product_on_one_receipt_count_as_one_purchase()
    {
        var receipt = Guid.NewGuid();

        PurchaseOccurrence[] occurrences =
        [
            Buy(Day(10, 1), 2, receipt),
            Buy(Day(10, 1), 1, receipt),
            Buy(Day(11, 1)),
            Buy(Day(12, 1)),
        ];

        var estimate = ReplenishmentCalculator.Calculate(occurrences, Day(12, 2));

        Assert.True(estimate.HasSufficientHistory);
        Assert.Equal(3, estimate.PurchaseCount);
        Assert.Equal(2, estimate.IntervalCount);
        Assert.Equal(31, estimate.MedianIntervalDays);
    }

    [Fact]
    public void Two_trips_on_the_same_day_count_once()
    {
        PurchaseOccurrence[] occurrences =
        [
            Buy(Day(11, 1)),
            Buy(Day(11, 1).AddHours(6)),
            Buy(Day(11, 8)),
        ];

        var estimate = ReplenishmentCalculator.Calculate(occurrences, Day(11, 9));

        Assert.False(estimate.HasSufficientHistory);
        Assert.Equal(2, estimate.PurchaseCount);
    }

    [Fact]
    public void An_old_last_purchase_reports_overdue()
    {
        PurchaseOccurrence[] occurrences =
        [
            Buy(Day(8, 11)),
            Buy(Day(8, 18)),
            Buy(Day(8, 25)),
            Buy(Day(9, 1)),
        ];

        var estimate = ReplenishmentCalculator.Calculate(occurrences, Day(12, 1));

        Assert.True(estimate.HasSufficientHistory);
        Assert.Equal(ReplenishmentStatus.Overdue, estimate.Status);
        Assert.Contains(InsightReasonCode.Overdue, estimate.Reasons);
        Assert.True(estimate.WindowEnd < Day(12, 1));
    }

    [Fact]
    public void A_long_gap_is_reported_next_to_the_usual_rhythm()
    {
        // Gaps of 7, 7, 40 and 7 days: the median is 7 and one gap is far longer.
        PurchaseOccurrence[] occurrences =
        [
            Buy(Day(8, 1)),
            Buy(Day(8, 8)),
            Buy(Day(8, 15)),
            Buy(Day(9, 24)),
            Buy(Day(10, 1)),
        ];

        var estimate = ReplenishmentCalculator.Calculate(occurrences, Day(10, 2));

        Assert.Equal(7, estimate.MedianIntervalDays);
        Assert.Contains(InsightReasonCode.LongGap, estimate.Reasons);
    }

    [Fact]
    public void The_same_input_always_gives_the_same_result()
    {
        PurchaseOccurrence[] occurrences =
        [
            Buy(Day(10, 1)),
            Buy(Day(10, 8)),
            Buy(Day(10, 15)),
        ];

        var first = ReplenishmentCalculator.Calculate(occurrences, Day(10, 16));
        var second = ReplenishmentCalculator.Calculate(occurrences, Day(10, 16));

        Assert.Equal(first.MedianIntervalDays, second.MedianIntervalDays);
        Assert.Equal(first.WindowStart, second.WindowStart);
        Assert.Equal(first.WindowEnd, second.WindowEnd);
        Assert.Equal(first.Status, second.Status);
        Assert.Equal(first.Confidence, second.Confidence);
        Assert.Equal(first.Reasons, second.Reasons);
    }

    [Fact]
    public void The_window_must_be_between_90_and_180_days()
    {
        Assert.Equal(90, ReplenishmentSettings.Create(90).WindowDays);
        Assert.Equal(180, ReplenishmentSettings.Create(180).WindowDays);
        Assert.Equal(120, ReplenishmentSettings.Default.WindowDays);

        Assert.Throws<ArgumentOutOfRangeException>(() => ReplenishmentSettings.Create(89));
        Assert.Throws<ArgumentOutOfRangeException>(() => ReplenishmentSettings.Create(181));
    }

    [Fact]
    public void An_occurrence_rejects_empty_ids_and_zero_quantity()
    {
        Assert.Throws<ArgumentException>(() =>
            new PurchaseOccurrence(Guid.Empty, ProductId, Day(11, 1), 1, 1.20m));
        Assert.Throws<ArgumentException>(() =>
            new PurchaseOccurrence(Guid.NewGuid(), Guid.Empty, Day(11, 1), 1, 1.20m));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PurchaseOccurrence(Guid.NewGuid(), ProductId, Day(11, 1), 0, 1.20m));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PurchaseOccurrence(Guid.NewGuid(), ProductId, Day(11, 1), 1, -0.01m));
    }
}

namespace RetailLoyalty.Domain.Insights;

/// <summary>
/// The rules an estimate uses: the rolling window, the minimum sample and the
/// thresholds for confidence. The values live here, not in the UI (spec 4.5).
/// </summary>
public sealed record ReplenishmentSettings
{
    public const int MinimumWindowDays = 90;
    public const int MaximumWindowDays = 180;
    public const int DefaultWindowDays = 120;

    /// <summary>Three distinct purchases are needed before any prediction.</summary>
    public const int MinimumPurchases = 3;

    /// <summary>Two measured gaps are needed before any prediction.</summary>
    public const int MinimumIntervals = 2;

    private ReplenishmentSettings(int windowDays) => WindowDays = windowDays;

    /// <summary>The rolling window in days. Older purchases are not used.</summary>
    public int WindowDays { get; }

    public static ReplenishmentSettings Default { get; } = new(DefaultWindowDays);

    /// <summary>Builds settings with a checked window of 90 to 180 days.</summary>
    public static ReplenishmentSettings Create(int windowDays)
    {
        if (windowDays is < MinimumWindowDays or > MaximumWindowDays)
        {
            throw new ArgumentOutOfRangeException(
                nameof(windowDays),
                $"The analysis window must be between {MinimumWindowDays} and {MaximumWindowDays} days.");
        }

        return new ReplenishmentSettings(windowDays);
    }
}

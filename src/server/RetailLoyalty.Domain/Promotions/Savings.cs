namespace RetailLoyalty.Domain.Promotions;

/// <summary>
/// The three savings measures. They are always reported apart: a potential saving
/// is not money the customer saved, and the demo never adds the three together.
/// </summary>
public enum SavingKind
{
    /// <summary>A current eligible offer against a stated reference price.</summary>
    Potential,

    /// <summary>A price difference seen in stored prices, with no purchase at that price.</summary>
    Observed,

    /// <summary>A completed synthetic purchase against a defensible reference price.</summary>
    RealisedDemo,
}

/// <summary>One saving with the two prices that produced it.</summary>
public sealed record Saving(
    SavingKind Kind,
    decimal Amount,
    string Currency,
    decimal ReferencePrice,
    decimal ComparisonPrice,
    int Quantity,
    string Basis);

/// <summary>
/// Money arithmetic for the three savings measures. It returns null, not zero,
/// when a saving cannot be defended: no reference price, units that do not match,
/// or a comparison price that is not lower.
/// </summary>
public static class SavingsCalculator
{
    /// <summary>Stored with every result so a later change is traceable.</summary>
    public const string CalculationVersion = "savings-1.0.0";

    public static Saving? Calculate(
        SavingKind kind,
        decimal referencePrice,
        decimal comparisonPrice,
        int quantity,
        string currency,
        bool unitsComparable,
        string basis)
    {
        if (quantity is < 1 or > 999)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "A saving needs a quantity between 1 and 999.");
        }

        if (currency is null || currency.Length != 3 || !currency.All(char.IsAsciiLetterUpper))
        {
            throw new ArgumentException("A currency must be a three-letter upper-case ISO 4217 code.", nameof(currency));
        }

        var trimmedBasis = (basis ?? string.Empty).Trim();
        if (trimmedBasis.Length is 0 or > 200)
        {
            throw new ArgumentException("A saving needs a basis of 1 to 200 characters.", nameof(basis));
        }

        if (decimal.Round(referencePrice, 4) != referencePrice
            || decimal.Round(comparisonPrice, 4) != comparisonPrice)
        {
            throw new ArgumentOutOfRangeException(
                nameof(referencePrice),
                "Savings prices use at most four decimal places.");
        }

        if (!unitsComparable || referencePrice <= 0 || comparisonPrice < 0)
        {
            return null;
        }

        if (referencePrice <= comparisonPrice)
        {
            return null;
        }

        var amount = decimal.Round(
            (referencePrice - comparisonPrice) * quantity,
            2,
            MidpointRounding.AwayFromZero);

        return amount <= 0
            ? null
            : new Saving(kind, amount, currency, referencePrice, comparisonPrice, quantity, trimmedBasis);
    }
}

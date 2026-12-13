namespace RetailLoyalty.Domain.Connectors;

/// <summary>
/// Check digit rules for GTIN-8, GTIN-12 (UPC-A), GTIN-13 (EAN-13) and GTIN-14.
/// Matching uses the GTIN first, so the check digit must be right before a code is
/// trusted (ADR-007).
/// </summary>
public static class GtinRules
{
    private static readonly int[] AllowedLengths = [8, 12, 13, 14];

    public static bool IsValid(string? gtin)
    {
        if (gtin is null || !AllowedLengths.Contains(gtin.Length))
        {
            return false;
        }

        foreach (var character in gtin)
        {
            if (!char.IsAsciiDigit(character))
            {
                return false;
            }
        }

        return CheckDigitIsValid(gtin);
    }

    /// <summary>
    /// Weights alternate 3 and 1 from the digit left of the check digit, moving left.
    /// The check digit is the number that makes the weighted sum a multiple of ten.
    /// </summary>
    private static bool CheckDigitIsValid(string gtin)
    {
        var sum = 0;
        var weight = 3;

        for (var index = gtin.Length - 2; index >= 0; index--)
        {
            sum += (gtin[index] - '0') * weight;
            weight = weight == 3 ? 1 : 3;
        }

        var expectedCheckDigit = (10 - (sum % 10)) % 10;
        return expectedCheckDigit == gtin[^1] - '0';
    }
}

using RetailLoyalty.Domain.Promotions;

namespace RetailLoyalty.Application.Promotions;

/// <summary>One eligibility code with the sentence the UI shows.</summary>
public sealed record EligibilityReasonView(string Code, string Text);

/// <summary>A product a promotion covers, with the retailer's listed price when known.</summary>
public sealed record PromotionProductView(
    Guid CanonicalProductId,
    string Name,
    string Unit,
    decimal? ListPrice,
    string Currency);

/// <summary>A promotion as the retailer admin sees it, including drafts and ended offers.</summary>
public sealed record PromotionView(
    Guid Id,
    Guid RetailerId,
    string RetailerName,
    string Title,
    string Terms,
    string Status,
    string DiscountType,
    decimal DiscountValue,
    string Currency,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    int MinimumQuantity,
    bool MemberOnly,
    bool Stackable,
    IReadOnlyList<PromotionProductView> Products,
    DateTimeOffset UpdatedAt);

/// <summary>Counts for the retailer promotions screen.</summary>
public sealed record PromotionSummaryView(int Total, int Active, int Scheduled, int Paused, int Expired);

public sealed record RetailerPromotionsView(
    IReadOnlyList<PromotionView> Promotions,
    PromotionSummaryView Summary);

/// <summary>
/// One offer for the signed-in customer. Money is the listed price, the offer price
/// and the potential saving; the reference basis says what the saving compares.
/// </summary>
public sealed record OfferView(
    Guid PromotionId,
    Guid RetailerId,
    string RetailerName,
    string Title,
    string Terms,
    string Status,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    decimal ListPrice,
    decimal OfferPrice,
    decimal? PotentialSaving,
    string Currency,
    bool Eligible,
    bool MemberOnly,
    bool Stackable,
    IReadOnlyList<string> ProductNames,
    IReadOnlyList<EligibilityReasonView> Reasons,
    string ReferenceBasis);

/// <summary>One saving line with both prices, so a reviewer can check the arithmetic.</summary>
public sealed record SavingLineView(
    string ProductName,
    decimal ReferencePrice,
    decimal ComparisonPrice,
    int Quantity,
    decimal Amount,
    string Basis);

/// <summary>One of the three measures. The three are never added together.</summary>
public sealed record SavingGroupView(
    string Kind,
    string Label,
    string Definition,
    decimal Total,
    string Currency,
    int ItemCount,
    IReadOnlyList<SavingLineView> Lines);

public sealed record SavingsSummaryView(
    SavingGroupView Potential,
    SavingGroupView Observed,
    SavingGroupView RealisedDemo,
    string SeparationNote,
    string CalculationVersion,
    DateTimeOffset CalculatedAt);

/// <summary>The input a retailer admin sends for a new or changed promotion.</summary>
public sealed record PromotionInput(
    string Title,
    string Terms,
    string DiscountType,
    decimal DiscountValue,
    string Currency,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    int MinimumQuantity,
    bool MemberOnly,
    bool Stackable,
    IReadOnlyList<Guid> ProductIds)
{
    public DiscountType ParseDiscountType()
    {
        if (!Enum.TryParse<DiscountType>(DiscountType, ignoreCase: true, out var parsed))
        {
            throw new Common.ValidationFailedException(
                "The discount type must be FixedAmount or Percentage.");
        }

        return parsed;
    }

    public IReadOnlyList<Guid> ProductIdsOrEmpty() => ProductIds ?? [];
}

/// <summary>Plain sentences for the eligibility codes. No AI writes these.</summary>
public static class EligibilityReasonText
{
    public static string For(EligibilityReasonCode code) => code switch
    {
        EligibilityReasonCode.ActiveWindow => "The offer is live now.",
        EligibilityReasonCode.ProductInScope => "The product is in the offer's scope.",
        EligibilityReasonCode.MinimumQuantityMet => "The minimum quantity is met.",
        EligibilityReasonCode.SimulatedMembership => "Simulated member price for this demo account.",
        EligibilityReasonCode.DiscountWithinPrice => "The discount keeps the price at zero or more.",
        EligibilityReasonCode.Expired => "The offer has expired.",
        EligibilityReasonCode.NotStarted => "The offer has not started yet.",
        EligibilityReasonCode.Paused => "The retailer paused this offer.",
        EligibilityReasonCode.Draft => "The offer is a draft and is not published.",
        EligibilityReasonCode.Archived => "The offer is archived.",
        EligibilityReasonCode.ProductNotInScope => "The product is not in the offer's scope.",
        EligibilityReasonCode.MinimumQuantityNotMet => "The minimum quantity is not met.",
        EligibilityReasonCode.MembershipRequired => "The offer needs membership that this account does not have.",
        EligibilityReasonCode.DiscountExceedsPrice => "The discount is larger than the price, so the offer is refused.",
        EligibilityReasonCode.InvalidPrice => "There is no defensible listed price for this product.",
        _ => "No explanation is recorded for this code.",
    };

    public static IReadOnlyList<EligibilityReasonView> Describe(IEnumerable<EligibilityReasonCode> codes) =>
        codes.Select(code => new EligibilityReasonView(code.ToString(), For(code))).ToArray();
}

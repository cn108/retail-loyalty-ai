namespace RetailLoyalty.Domain.Promotions;

/// <summary>The stored lifecycle state of a simulated promotion.</summary>
public enum PromotionStatus
{
    Draft,
    Scheduled,
    Active,
    Paused,
    Expired,
    Archived,
}

/// <summary>How a simulated promotion reduces a price.</summary>
public enum DiscountType
{
    /// <summary>A fixed amount off the listed price, in the promotion currency.</summary>
    FixedAmount,

    /// <summary>A percentage off the listed price, from 0.01 to 100.</summary>
    Percentage,
}

/// <summary>
/// Why an offer is or is not available to a customer. Each code maps to one plain
/// sentence in the application layer, so the UI and the tests share the reason.
/// </summary>
public enum EligibilityReasonCode
{
    ActiveWindow,
    ProductInScope,
    MinimumQuantityMet,
    SimulatedMembership,
    DiscountWithinPrice,
    Expired,
    NotStarted,
    Paused,
    Draft,
    Archived,
    ProductNotInScope,
    MinimumQuantityNotMet,
    MembershipRequired,
    DiscountExceedsPrice,
    InvalidPrice,
}

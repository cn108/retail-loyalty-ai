namespace RetailLoyalty.Domain.Promotions;

/// <summary>What one promotion does to one price at one moment.</summary>
public sealed record PromotionQuote(
    bool Eligible,
    decimal? ListPrice,
    decimal? DiscountAmount,
    decimal? OfferPrice,
    IReadOnlyList<EligibilityReasonCode> Reasons);

/// <summary>
/// Determines eligibility on the server: the window, the products, the quantity,
/// the simulated membership and the price limit. A discount that would make the
/// price negative makes the offer ineligible instead of clamping the price to zero.
/// </summary>
public static class PromotionPricing
{
    public static PromotionQuote Quote(
        Promotion promotion,
        decimal listPrice,
        int quantity,
        DateTimeOffset now,
        bool customerIsSimulatedMember = true)
    {
        ArgumentNullException.ThrowIfNull(promotion);

        var reasons = new List<EligibilityReasonCode>();
        var priceIsValid = listPrice > 0 && decimal.Round(listPrice, 2) == listPrice;

        if (!priceIsValid)
        {
            reasons.Add(EligibilityReasonCode.InvalidPrice);
        }

        reasons.Add(promotion.StatusAt(now) switch
        {
            PromotionStatus.Active => EligibilityReasonCode.ActiveWindow,
            PromotionStatus.Scheduled => EligibilityReasonCode.NotStarted,
            PromotionStatus.Paused => EligibilityReasonCode.Paused,
            PromotionStatus.Expired => EligibilityReasonCode.Expired,
            PromotionStatus.Archived => EligibilityReasonCode.Archived,
            _ => EligibilityReasonCode.Draft,
        });

        if (quantity < promotion.MinimumQuantity)
        {
            reasons.Add(EligibilityReasonCode.MinimumQuantityNotMet);
        }
        else
        {
            reasons.Add(EligibilityReasonCode.MinimumQuantityMet);
        }

        if (promotion.MemberOnly)
        {
            reasons.Add(customerIsSimulatedMember
                ? EligibilityReasonCode.SimulatedMembership
                : EligibilityReasonCode.MembershipRequired);
        }

        decimal? discount = null;
        decimal? offerPrice = null;

        if (priceIsValid)
        {
            var candidate = promotion.DiscountType == DiscountType.Percentage
                ? decimal.Round(
                    listPrice * promotion.DiscountValue / 100m,
                    2,
                    MidpointRounding.AwayFromZero)
                : promotion.DiscountValue;

            if (candidate > listPrice)
            {
                reasons.Add(EligibilityReasonCode.DiscountExceedsPrice);
            }
            else
            {
                discount = candidate;
                offerPrice = listPrice - candidate;
                reasons.Add(EligibilityReasonCode.DiscountWithinPrice);
            }
        }

        var eligible = reasons.All(reason => reason is
            EligibilityReasonCode.ActiveWindow
            or EligibilityReasonCode.MinimumQuantityMet
            or EligibilityReasonCode.SimulatedMembership
            or EligibilityReasonCode.DiscountWithinPrice);

        return new PromotionQuote(eligible, listPrice, discount, offerPrice, reasons);
    }
}

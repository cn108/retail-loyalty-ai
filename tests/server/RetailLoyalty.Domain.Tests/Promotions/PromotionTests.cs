using RetailLoyalty.Domain.Promotions;

namespace RetailLoyalty.Domain.Tests.Promotions;

/// <summary>
/// Promotion lifecycle, price arithmetic and the three savings measures, with the
/// expected values written by hand.
/// </summary>
public sealed class PromotionTests
{
    private static readonly Guid RetailerId = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid ProductId = Guid.Parse("aaaaaaaa-1111-4111-8111-111111111111");
    private static readonly Guid OtherProductId = Guid.Parse("bbbbbbbb-1111-4111-8111-111111111111");
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);

    private static Promotion NewPromotion(
        DiscountType type = DiscountType.FixedAmount,
        decimal value = 0.20m,
        int minimumQuantity = 1,
        bool memberOnly = false,
        DateTimeOffset? startsAt = null,
        DateTimeOffset? endsAt = null) =>
        Promotion.Create(
            RetailerId,
            "20p off porridge",
            "One pack per customer. Simulated offer.",
            type,
            value,
            "GBP",
            startsAt ?? Now.AddDays(-1),
            endsAt ?? Now.AddDays(7),
            minimumQuantity,
            memberOnly,
            stackable: false,
            [ProductId],
            Now.AddDays(-2));

    [Fact]
    public void A_new_promotion_is_a_draft_with_its_products()
    {
        var promotion = NewPromotion();

        Assert.Equal(PromotionStatus.Draft, promotion.Status);
        Assert.Equal(PromotionStatus.Draft, promotion.StatusAt(Now));
        Assert.Single(promotion.Products);
        Assert.True(promotion.Covers(ProductId));
        Assert.False(promotion.Covers(OtherProductId));
        Assert.Equal(Now.AddDays(-2), promotion.CreatedAt);
    }

    [Fact]
    public void Creation_rejects_an_impossible_offer()
    {
        Assert.Throws<ArgumentException>(() => NewPromotion(endsAt: Now.AddDays(-5)));
        Assert.Throws<ArgumentOutOfRangeException>(() => NewPromotion(value: 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => NewPromotion(value: 101m, type: DiscountType.Percentage));
        Assert.Throws<ArgumentOutOfRangeException>(() => NewPromotion(value: 0.125m));
        Assert.Throws<ArgumentOutOfRangeException>(() => NewPromotion(minimumQuantity: 0));

        Assert.Throws<ArgumentException>(() => Promotion.Create(
            RetailerId,
            " ",
            "Terms",
            DiscountType.FixedAmount,
            0.10m,
            "GBP",
            Now,
            Now.AddDays(1),
            1,
            false,
            false,
            [ProductId],
            Now));

        Assert.Throws<ArgumentException>(() => Promotion.Create(
            RetailerId,
            "Title",
            "Terms",
            DiscountType.FixedAmount,
            0.10m,
            "GBP",
            Now,
            Now.AddDays(1),
            1,
            false,
            false,
            [],
            Now));

        Assert.Throws<ArgumentException>(() => Promotion.Create(
            RetailerId,
            "Title",
            "Terms",
            DiscountType.FixedAmount,
            0.10m,
            "gbp",
            Now,
            Now.AddDays(1),
            1,
            false,
            false,
            [ProductId],
            Now));
    }

    [Fact]
    public void Activation_before_the_start_schedules_the_promotion()
    {
        var promotion = NewPromotion(startsAt: Now.AddDays(3), endsAt: Now.AddDays(10));

        promotion.Activate(Now);

        Assert.Equal(PromotionStatus.Scheduled, promotion.Status);
        Assert.Equal(PromotionStatus.Scheduled, promotion.StatusAt(Now));
        Assert.Equal(PromotionStatus.Active, promotion.StatusAt(Now.AddDays(4)));
    }

    [Fact]
    public void An_ended_promotion_cannot_be_activated_again()
    {
        var promotion = NewPromotion(startsAt: Now.AddDays(-10), endsAt: Now.AddDays(-1));
        promotion.Expire(Now);

        Assert.Throws<InvalidPromotionStateException>(() => promotion.Activate(Now));

        promotion.Archive(Now);
        Assert.Equal(PromotionStatus.Archived, promotion.Status);
        Assert.Throws<InvalidPromotionStateException>(() => promotion.Pause(Now));
    }

    [Fact]
    public void Pause_and_resume_follow_the_state_machine()
    {
        var promotion = NewPromotion();

        Assert.Throws<InvalidPromotionStateException>(() => promotion.Pause(Now));

        promotion.Activate(Now);
        Assert.Equal(PromotionStatus.Active, promotion.Status);

        promotion.Pause(Now);
        Assert.Equal(PromotionStatus.Paused, promotion.Status);

        promotion.Activate(Now);
        Assert.Equal(PromotionStatus.Active, promotion.Status);
    }

    [Fact]
    public void A_stored_active_promotion_reads_as_expired_after_its_end()
    {
        var promotion = NewPromotion(startsAt: Now.AddDays(-5), endsAt: Now.AddDays(1));
        promotion.Activate(Now);

        Assert.Equal(PromotionStatus.Active, promotion.StatusAt(Now));
        Assert.Equal(PromotionStatus.Expired, promotion.StatusAt(Now.AddDays(2)));
    }

    [Fact]
    public void An_active_fixed_discount_gives_an_offer_price()
    {
        var promotion = NewPromotion();
        promotion.Activate(Now);

        var quote = PromotionPricing.Quote(promotion, 2.15m, quantity: 1, Now);

        Assert.True(quote.Eligible);
        Assert.Equal(0.20m, quote.DiscountAmount);
        Assert.Equal(1.95m, quote.OfferPrice);
        Assert.Contains(EligibilityReasonCode.ActiveWindow, quote.Reasons);
        Assert.Contains(EligibilityReasonCode.DiscountWithinPrice, quote.Reasons);
    }

    [Fact]
    public void A_percentage_discount_rounds_away_from_zero()
    {
        var promotion = NewPromotion(DiscountType.Percentage, 10m);
        promotion.Activate(Now);

        var quote = PromotionPricing.Quote(promotion, 2.15m, quantity: 1, Now);

        // 2.15 x 10% = 0.215, which rounds to 0.22 at two decimal places.
        Assert.Equal(0.22m, quote.DiscountAmount);
        Assert.Equal(1.93m, quote.OfferPrice);
    }

    [Fact]
    public void A_discount_larger_than_the_price_is_refused_not_clamped()
    {
        var promotion = NewPromotion(value: 5.00m);
        promotion.Activate(Now);

        var quote = PromotionPricing.Quote(promotion, 2.15m, quantity: 1, Now);

        Assert.False(quote.Eligible);
        Assert.Null(quote.OfferPrice);
        Assert.Contains(EligibilityReasonCode.DiscountExceedsPrice, quote.Reasons);
    }

    [Fact]
    public void An_expired_promotion_is_not_eligible()
    {
        var promotion = NewPromotion(startsAt: Now.AddDays(-10), endsAt: Now.AddDays(-1));
        promotion.Expire(Now);

        var quote = PromotionPricing.Quote(promotion, 2.15m, quantity: 1, Now);

        Assert.False(quote.Eligible);
        Assert.Contains(EligibilityReasonCode.Expired, quote.Reasons);
        Assert.DoesNotContain(EligibilityReasonCode.ActiveWindow, quote.Reasons);
    }

    [Fact]
    public void A_minimum_quantity_must_be_met()
    {
        var promotion = NewPromotion(minimumQuantity: 2);
        promotion.Activate(Now);

        var single = PromotionPricing.Quote(promotion, 2.15m, quantity: 1, Now);
        var pair = PromotionPricing.Quote(promotion, 2.15m, quantity: 2, Now);

        Assert.False(single.Eligible);
        Assert.Contains(EligibilityReasonCode.MinimumQuantityNotMet, single.Reasons);
        Assert.True(pair.Eligible);
    }

    [Fact]
    public void A_member_only_offer_needs_the_simulated_membership()
    {
        var promotion = NewPromotion(memberOnly: true);
        promotion.Activate(Now);

        var member = PromotionPricing.Quote(promotion, 2.15m, 1, Now);
        var guest = PromotionPricing.Quote(promotion, 2.15m, 1, Now, customerIsSimulatedMember: false);

        Assert.True(member.Eligible);
        Assert.Contains(EligibilityReasonCode.SimulatedMembership, member.Reasons);
        Assert.False(guest.Eligible);
        Assert.Contains(EligibilityReasonCode.MembershipRequired, guest.Reasons);
    }

    [Fact]
    public void The_quote_is_the_same_each_time_it_is_asked()
    {
        var promotion = NewPromotion(DiscountType.Percentage, 12.5m);
        promotion.Activate(Now);

        var first = PromotionPricing.Quote(promotion, 4.75m, 1, Now);
        var second = PromotionPricing.Quote(promotion, 4.75m, 1, Now);

        Assert.Equal(first.OfferPrice, second.OfferPrice);
        Assert.Equal(first.DiscountAmount, second.DiscountAmount);
        Assert.Equal(first.Reasons, second.Reasons);
    }

    [Fact]
    public void Potential_observed_and_realised_savings_are_calculated_apart()
    {
        var potential = SavingsCalculator.Calculate(
            SavingKind.Potential, 2.15m, 1.95m, 1, "GBP", unitsComparable: true, "listed price");
        var observed = SavingsCalculator.Calculate(
            SavingKind.Observed, 2.40m, 2.15m, 2, "GBP", unitsComparable: true, "last paid price");
        var realised = SavingsCalculator.Calculate(
            SavingKind.RealisedDemo, 2.40m, 2.15m, 3, "GBP", unitsComparable: true, "highest listing");

        Assert.NotNull(potential);
        Assert.NotNull(observed);
        Assert.NotNull(realised);
        Assert.Equal(0.20m, potential.Amount);
        Assert.Equal(0.50m, observed.Amount);
        Assert.Equal(0.75m, realised.Amount);
        Assert.Equal(SavingKind.Potential, potential.Kind);
        Assert.Equal(SavingKind.Observed, observed.Kind);
        Assert.Equal(SavingKind.RealisedDemo, realised.Kind);
    }

    [Fact]
    public void A_saving_is_omitted_when_it_cannot_be_defended()
    {
        Assert.Null(SavingsCalculator.Calculate(
            SavingKind.Potential, 2.15m, 1.95m, 1, "GBP", unitsComparable: false, "units differ"));
        Assert.Null(SavingsCalculator.Calculate(
            SavingKind.Observed, 2.15m, 2.15m, 1, "GBP", unitsComparable: true, "no difference"));
        Assert.Null(SavingsCalculator.Calculate(
            SavingKind.Observed, 2.15m, 2.40m, 1, "GBP", unitsComparable: true, "more expensive"));
        Assert.Null(SavingsCalculator.Calculate(
            SavingKind.RealisedDemo, 0m, 1.00m, 1, "GBP", unitsComparable: true, "no reference"));
    }

    [Fact]
    public void A_saving_rounds_to_two_decimal_places()
    {
        var saving = SavingsCalculator.Calculate(
            SavingKind.Observed, 2.155m, 1.00m, 1, "GBP", unitsComparable: true, "rounding case");

        Assert.NotNull(saving);
        Assert.Equal(1.16m, saving.Amount);
    }

    [Fact]
    public void A_saving_rejects_a_bad_quantity_currency_or_basis()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SavingsCalculator.Calculate(
            SavingKind.Potential, 2.15m, 1.95m, 0, "GBP", true, "basis"));
        Assert.Throws<ArgumentException>(() => SavingsCalculator.Calculate(
            SavingKind.Potential, 2.15m, 1.95m, 1, "gbp", true, "basis"));
        Assert.Throws<ArgumentException>(() => SavingsCalculator.Calculate(
            SavingKind.Potential, 2.15m, 1.95m, 1, "GBP", true, " "));
    }
}

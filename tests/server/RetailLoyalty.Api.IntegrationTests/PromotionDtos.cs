namespace RetailLoyalty.Api.IntegrationTests;

internal sealed record PromotionEligibilityDto(string Code, string Text);

internal sealed record PromotionProductDto(
    Guid CanonicalProductId,
    string Name,
    string Unit,
    decimal? ListPrice,
    string Currency);

internal sealed record PromotionDto(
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
    List<PromotionProductDto> Products,
    DateTimeOffset UpdatedAt);

internal sealed record PromotionSummaryDto(int Total, int Active, int Scheduled, int Paused, int Expired);

internal sealed record RetailerPromotionsDto(
    List<PromotionDto> Promotions,
    PromotionSummaryDto Summary);

internal sealed record OfferDto(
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
    List<string> ProductNames,
    List<PromotionEligibilityDto> Reasons,
    string ReferenceBasis);

internal sealed record SavingLineDto(
    string ProductName,
    decimal ReferencePrice,
    decimal ComparisonPrice,
    int Quantity,
    decimal Amount,
    string Basis);

internal sealed record SavingGroupDto(
    string Kind,
    string Label,
    string Definition,
    decimal Total,
    string Currency,
    int ItemCount,
    List<SavingLineDto> Lines);

internal sealed record SavingsSummaryDto(
    SavingGroupDto Potential,
    SavingGroupDto Observed,
    SavingGroupDto RealisedDemo,
    string SeparationNote,
    string CalculationVersion,
    DateTimeOffset CalculatedAt);

namespace RetailLoyalty.Api.IntegrationTests;

internal sealed record InsightReasonDto(string Code, string Text);

internal sealed record ReplenishmentDto(
    Guid CanonicalProductId,
    string ProductName,
    string Brand,
    string Unit,
    string Currency,
    int PurchaseCount,
    int IntervalCount,
    int? MedianIntervalDays,
    int? VariabilityDays,
    int? TypicalQuantity,
    DateTimeOffset? LastPurchasedAt,
    DateTimeOffset? WindowStart,
    DateTimeOffset? WindowEnd,
    string Status,
    string Confidence,
    bool HasSufficientHistory,
    bool Dismissed,
    List<InsightReasonDto> Reasons,
    string CalculationVersion,
    DateTimeOffset CalculatedAt);

internal sealed record RepeatPurchaseDto(
    Guid CanonicalProductId,
    string ProductName,
    string Brand,
    string Unit,
    string Currency,
    int PurchaseCount,
    int IntervalCount,
    int? MedianIntervalDays,
    int? TypicalQuantity,
    decimal TotalSpend,
    DateTimeOffset? LastPurchasedAt,
    string CalculationVersion);

internal sealed record InsightsSummaryDto(
    int ProductsWithHistory,
    int RepeatPurchases,
    int DueNow,
    int Overdue,
    int InsufficientHistory,
    int Dismissed,
    List<ReplenishmentDto> NextUp,
    string CalculationVersion,
    DateTimeOffset CalculatedAt);

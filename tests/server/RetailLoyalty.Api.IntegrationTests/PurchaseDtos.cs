namespace RetailLoyalty.Api.IntegrationTests;

internal sealed record PurchaseItemDto(
    string RawDescription,
    string? Gtin,
    Guid? CanonicalProductId,
    string? CanonicalName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal,
    bool Resolved);

internal sealed record PurchaseDto(
    Guid Id,
    Guid RetailerId,
    string RetailerName,
    string? StoreName,
    DateTimeOffset OccurredAt,
    string Currency,
    decimal Total,
    string SourceLabel,
    DateTimeOffset ImportedAt,
    List<PurchaseItemDto> Items);

internal sealed record PagedPurchasesDto(
    List<PurchaseDto> Purchases,
    int Page,
    int PageSize,
    int TotalCount,
    decimal TotalSpend);

internal sealed record ImportIssueDto(int LineNumber, string Reason);

internal sealed record ImportResultDto(
    Guid BatchId,
    string Status,
    int PurchasesImported,
    int PurchasesSkipped,
    int RowsRejected,
    bool Duplicate,
    List<ImportIssueDto> Issues);

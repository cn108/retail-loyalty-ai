using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Purchases;

namespace RetailLoyalty.Application.Purchases;

/// <summary>One receipt line as the customer sees it.</summary>
public sealed record PurchaseItemView(
    string RawDescription,
    string? Gtin,
    Guid? CanonicalProductId,
    string? CanonicalName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal,
    bool Resolved);

/// <summary>One purchase with its lines, source and imported date.</summary>
public sealed record PurchaseView(
    Guid Id,
    Guid RetailerId,
    string RetailerName,
    string? StoreName,
    DateTimeOffset OccurredAt,
    string Currency,
    decimal Total,
    string SourceLabel,
    DateTimeOffset ImportedAt,
    IReadOnlyList<PurchaseItemView> Items);

/// <summary>One page of the customer's history. Totals cover the whole filter, not the page.</summary>
public sealed record PagedPurchasesView(
    IReadOnlyList<PurchaseView> Purchases,
    int Page,
    int PageSize,
    int TotalCount,
    decimal TotalSpend);

/// <summary>What the caller asked to see in the history.</summary>
public sealed record PurchaseFilter(
    DateTimeOffset? From,
    DateTimeOffset? To,
    Guid? RetailerId,
    string? Search,
    int Page,
    int PageSize)
{
    public const int MaxPageSize = 50;
    public const int MaxSearchLength = 100;

    /// <summary>Reads and checks the raw query values.</summary>
    public static PurchaseFilter Create(
        DateTimeOffset? from,
        DateTimeOffset? to,
        Guid? retailerId,
        string? search,
        int page,
        int pageSize)
    {
        if (from is not null && to is not null && from > to)
        {
            throw new ValidationFailedException("The start of the date range must be before the end.");
        }

        if (page < 1)
        {
            throw new ValidationFailedException("The page number starts at 1.");
        }

        if (pageSize is < 1 or > MaxPageSize)
        {
            throw new ValidationFailedException($"The page size must be between 1 and {MaxPageSize}.");
        }

        var trimmed = (search ?? string.Empty).Trim();
        if (trimmed.Length > MaxSearchLength)
        {
            throw new ValidationFailedException(
                $"The search text must be {MaxSearchLength} characters or fewer.");
        }

        return new PurchaseFilter(from, to, retailerId, trimmed.Length == 0 ? null : trimmed, page, pageSize);
    }
}

/// <summary>What one import did, including rejected rows.</summary>
public sealed record PurchaseImportResultView(
    Guid BatchId,
    ImportBatchStatus Status,
    int PurchasesImported,
    int PurchasesSkipped,
    int RowsRejected,
    bool Duplicate,
    IReadOnlyList<ImportIssueView> Issues);

/// <summary>One rejected row from an import.</summary>
public sealed record ImportIssueView(int LineNumber, string Reason);

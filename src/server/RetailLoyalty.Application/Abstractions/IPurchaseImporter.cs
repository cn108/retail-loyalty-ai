using RetailLoyalty.Domain.Purchases;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>One line of an import row, before any product matching.</summary>
public sealed record PurchaseImportLine(string RawDescription, string? Gtin, int Quantity, decimal UnitPrice);

/// <summary>One purchase in an import batch.</summary>
public sealed record PurchaseImportRow(
    Guid RetailerId,
    Guid? StoreId,
    string ExternalReference,
    string Currency,
    DateTimeOffset OccurredAt,
    IReadOnlyList<PurchaseImportLine> Lines);

/// <summary>A whole import request for one customer.</summary>
public sealed record PurchaseBatchRequest(
    string SourceLabel,
    string IdempotencyKey,
    IReadOnlyList<PurchaseImportRow> Rows);

/// <summary>The stored outcome of an import attempt.</summary>
public sealed record PurchaseImportOutcome(
    Guid BatchId,
    ImportBatchStatus Status,
    int PurchasesImported,
    int PurchasesSkipped,
    IReadOnlyList<(int LineNumber, string Reason)> Issues,
    bool Duplicate);

/// <summary>
/// Imports a batch of purchases for one customer. The same idempotency key returns
/// the stored batch, and a purchase whose external reference already exists is
/// skipped, so a repeat import adds nothing.
/// </summary>
public interface IPurchaseImporter
{
    Task<PurchaseImportOutcome> ImportAsync(
        Guid customerId,
        PurchaseBatchRequest request,
        CancellationToken cancellationToken);
}

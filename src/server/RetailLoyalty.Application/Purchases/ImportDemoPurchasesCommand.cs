using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Identity;

namespace RetailLoyalty.Application.Purchases;

/// <summary>
/// Imports the fixed synthetic history for the signed-in customer. The customer id
/// comes from the authentication ticket. The default idempotency key means a second
/// click reports the stored batch instead of importing again.
/// </summary>
public sealed class ImportDemoPurchasesCommand(
    ICurrentUser currentUser,
    ISimulatedPurchaseSource source,
    IPurchaseImporter importer,
    IClock clock)
{
    public const string DefaultIdempotencyKey = "demo-history-v1";
    public const int MaxKeyLength = 100;

    public async Task<PurchaseImportResultView> HandleAsync(
        string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var customerId = currentUser.UserId;
        if (!currentUser.IsInRole(DemoRoles.Customer) || customerId is null)
        {
            throw new ForbiddenAccessException("A demo purchase import belongs to a customer account.");
        }

        var key = string.IsNullOrWhiteSpace(idempotencyKey)
            ? DefaultIdempotencyKey
            : idempotencyKey.Trim();

        if (key.Length > MaxKeyLength)
        {
            throw new ValidationFailedException(
                $"The idempotency key must be {MaxKeyLength} characters or fewer.");
        }

        var rows = source.Create(customerId.Value, clock.UtcNow);
        var outcome = await importer
            .ImportAsync(
                customerId.Value,
                new PurchaseBatchRequest(source.SourceLabel, key, rows),
                cancellationToken)
            .ConfigureAwait(false);

        return new PurchaseImportResultView(
            outcome.BatchId,
            outcome.Status,
            outcome.PurchasesImported,
            outcome.PurchasesSkipped,
            outcome.Issues.Count,
            outcome.Duplicate,
            outcome.Issues.Select(issue => new ImportIssueView(issue.LineNumber, issue.Reason)).ToArray());
    }
}

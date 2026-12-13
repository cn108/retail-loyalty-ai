using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Identity;

namespace RetailLoyalty.Application.Insights;

/// <summary>Resolves the signed-in customer from claims for every insight use case.</summary>
internal static class InsightRequester
{
    public static Guid CustomerId(ICurrentUser currentUser)
    {
        if (currentUser.IsInRole(DemoRoles.Customer) && currentUser.UserId is { } customerId)
        {
            return customerId;
        }

        throw new ForbiddenAccessException("Purchase insights belong to a customer account.");
    }
}

/// <summary>Counts and the nearest replenishment suggestions for the caller.</summary>
public sealed class GetInsightsSummaryQuery(ICurrentUser currentUser, IInsightReader reader)
{
    public Task<InsightsSummaryView> HandleAsync(CancellationToken cancellationToken) =>
        reader.ReadSummaryAsync(InsightRequester.CustomerId(currentUser), cancellationToken);
}

/// <summary>Observed repeat purchases: count, median gap and typical quantity.</summary>
public sealed class GetRepeatPurchasesQuery(ICurrentUser currentUser, IInsightReader reader)
{
    public Task<IReadOnlyList<RepeatPurchaseView>> HandleAsync(CancellationToken cancellationToken) =>
        reader.ReadRepeatPurchasesAsync(InsightRequester.CustomerId(currentUser), cancellationToken);
}

/// <summary>Every product with history, its prediction or the reason it has none.</summary>
public sealed class GetReplenishmentQuery(ICurrentUser currentUser, IInsightReader reader)
{
    public Task<IReadOnlyList<ReplenishmentView>> HandleAsync(CancellationToken cancellationToken) =>
        reader.ReadReplenishmentsAsync(InsightRequester.CustomerId(currentUser), cancellationToken);
}

/// <summary>Hides the suggestion for one product the caller has bought.</summary>
public sealed class DismissInsightCommand(
    ICurrentUser currentUser,
    IInsightReader reader,
    IInsightDismissalStore store,
    IClock clock)
{
    public async Task HandleAsync(Guid canonicalProductId, CancellationToken cancellationToken)
    {
        var customerId = InsightRequester.CustomerId(currentUser);
        await EnsureInHistoryAsync(customerId, canonicalProductId, cancellationToken).ConfigureAwait(false);

        await store
            .DismissAsync(customerId, canonicalProductId, clock.UtcNow, cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task EnsureInHistoryAsync(
        Guid customerId,
        Guid canonicalProductId,
        CancellationToken cancellationToken)
    {
        var suggestions = await reader
            .ReadReplenishmentsAsync(customerId, cancellationToken)
            .ConfigureAwait(false);

        if (suggestions.All(suggestion => suggestion.CanonicalProductId != canonicalProductId))
        {
            throw new NotFoundException(
                "No product with that id is in this customer's purchase history.");
        }
    }
}

/// <summary>Brings a hidden suggestion back.</summary>
public sealed class RestoreInsightCommand(
    ICurrentUser currentUser,
    IInsightReader reader,
    IInsightDismissalStore store)
{
    public async Task HandleAsync(Guid canonicalProductId, CancellationToken cancellationToken)
    {
        var customerId = InsightRequester.CustomerId(currentUser);
        var suggestions = await reader
            .ReadReplenishmentsAsync(customerId, cancellationToken)
            .ConfigureAwait(false);

        if (suggestions.All(suggestion => suggestion.CanonicalProductId != canonicalProductId))
        {
            throw new NotFoundException(
                "No product with that id is in this customer's purchase history.");
        }

        await store.RestoreAsync(customerId, canonicalProductId, cancellationToken).ConfigureAwait(false);
    }
}

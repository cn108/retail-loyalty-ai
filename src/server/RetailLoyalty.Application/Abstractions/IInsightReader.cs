using RetailLoyalty.Application.Insights;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>
/// Reads one customer's repeat-purchase patterns. The customer id comes from the
/// authentication ticket, never from the request. Every figure is calculated from
/// stored synthetic purchases and the calculation version is returned with it.
/// </summary>
public interface IInsightReader
{
    Task<InsightsSummaryView> ReadSummaryAsync(Guid customerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<RepeatPurchaseView>> ReadRepeatPurchasesAsync(
        Guid customerId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ReplenishmentView>> ReadReplenishmentsAsync(
        Guid customerId,
        CancellationToken cancellationToken);
}

/// <summary>Stores the customer's choice to hide a suggestion for one product.</summary>
public interface IInsightDismissalStore
{
    Task<IReadOnlySet<Guid>> ReadAsync(Guid customerId, CancellationToken cancellationToken);

    Task DismissAsync(
        Guid customerId,
        Guid canonicalProductId,
        DateTimeOffset dismissedAt,
        CancellationToken cancellationToken);

    /// <summary>Removes the choice. Returns false when there was nothing to restore.</summary>
    Task<bool> RestoreAsync(
        Guid customerId,
        Guid canonicalProductId,
        CancellationToken cancellationToken);
}

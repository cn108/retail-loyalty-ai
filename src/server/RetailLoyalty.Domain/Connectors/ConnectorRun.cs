namespace RetailLoyalty.Domain.Connectors;

public enum ConnectorRunOutcome
{
    Succeeded,
    Failed,
}

/// <summary>
/// One refresh attempt against a retailer connector. A failed simulated run is
/// always safe to retry, because it changes no external system.
/// </summary>
public sealed class ConnectorRun
{
    private ConnectorRun()
    {
    }

    public Guid Id { get; private set; }

    public Guid RetailerId { get; private set; }

    public string ConnectorKey { get; private set; } = string.Empty;

    public ConnectorRunOutcome Outcome { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset FinishedAt { get; private set; }

    public int ItemCount { get; private set; }

    public string? FailureReason { get; private set; }

    public bool SafeToRetry { get; private set; }

    public const int FailureReasonMaxLength = 400;

    public static ConnectorRun Succeeded(
        Guid retailerId,
        string connectorKey,
        DateTimeOffset startedAt,
        DateTimeOffset finishedAt,
        int itemCount)
    {
        EnsureIdentity(retailerId, connectorKey, startedAt, finishedAt);

        if (itemCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(itemCount), "An item count cannot be negative.");
        }

        return new ConnectorRun
        {
            Id = Guid.NewGuid(),
            RetailerId = retailerId,
            ConnectorKey = connectorKey.Trim(),
            Outcome = ConnectorRunOutcome.Succeeded,
            StartedAt = startedAt,
            FinishedAt = finishedAt,
            ItemCount = itemCount,
            SafeToRetry = true,
        };
    }

    public static ConnectorRun Failed(
        Guid retailerId,
        string connectorKey,
        DateTimeOffset startedAt,
        DateTimeOffset finishedAt,
        string failureReason)
    {
        EnsureIdentity(retailerId, connectorKey, startedAt, finishedAt);

        var trimmed = (failureReason ?? string.Empty).Trim();
        if (trimmed.Length is 0 or > FailureReasonMaxLength)
        {
            throw new ArgumentException(
                $"A failure reason must be between 1 and {FailureReasonMaxLength} characters.",
                nameof(failureReason));
        }

        return new ConnectorRun
        {
            Id = Guid.NewGuid(),
            RetailerId = retailerId,
            ConnectorKey = connectorKey.Trim(),
            Outcome = ConnectorRunOutcome.Failed,
            StartedAt = startedAt,
            FinishedAt = finishedAt,
            ItemCount = 0,
            FailureReason = trimmed,
            SafeToRetry = true,
        };
    }

    private static void EnsureIdentity(
        Guid retailerId,
        string connectorKey,
        DateTimeOffset startedAt,
        DateTimeOffset finishedAt)
    {
        if (retailerId == Guid.Empty)
        {
            throw new ArgumentException("A run needs a retailer id.", nameof(retailerId));
        }

        if (!RetailerConnectorDescriptor.IsValidKey(connectorKey))
        {
            throw new ArgumentException("A run needs a valid connector key.", nameof(connectorKey));
        }

        if (startedAt == default || finishedAt == default)
        {
            throw new ArgumentException("A run needs a start and a finish time.");
        }

        if (finishedAt < startedAt)
        {
            throw new ArgumentException("A run cannot finish before it starts.", nameof(finishedAt));
        }
    }
}

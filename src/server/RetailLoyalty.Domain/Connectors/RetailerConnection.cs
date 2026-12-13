namespace RetailLoyalty.Domain.Connectors;

/// <summary>
/// One retailer connector and its lifecycle state. The state changes only through
/// the methods below, so an invalid order of actions is refused instead of stored.
/// Every connection in this product is simulated.
/// </summary>
public sealed class RetailerConnection
{
    private RetailerConnection()
    {
    }

    public Guid Id { get; private set; }

    public Guid RetailerId { get; private set; }

    public string ConnectorKey { get; private set; } = string.Empty;

    public ConnectorState State { get; private set; }

    public bool IsSimulated { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public DateTimeOffset? LastConnectedAt { get; private set; }

    public DateTimeOffset? LastDisconnectedAt { get; private set; }

    public DateTimeOffset? LastRefreshAt { get; private set; }

    public string? LastError { get; private set; }

    public const int ErrorMaxLength = 400;

    public static RetailerConnection CreateSimulated(Guid retailerId, string connectorKey, DateTimeOffset now)
    {
        if (retailerId == Guid.Empty)
        {
            throw new ArgumentException("A connection needs a retailer id.", nameof(retailerId));
        }

        if (!RetailerConnectorDescriptor.IsValidKey(connectorKey))
        {
            throw new ArgumentException(
                "A connector key must be 3 to 60 lower-case letters, digits or hyphens.",
                nameof(connectorKey));
        }

        EnsureTimestamp(now, nameof(now));

        return new RetailerConnection
        {
            Id = Guid.NewGuid(),
            RetailerId = retailerId,
            ConnectorKey = connectorKey.Trim(),
            State = ConnectorState.Available,
            IsSimulated = true,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    public void Connect(DateTimeOffset now)
    {
        EnsureTimestamp(now, nameof(now));

        if (State is ConnectorState.Connected or ConnectorState.RefreshRequired)
        {
            throw new InvalidConnectorStateException("The connector is already connected.");
        }

        // A reconnect after a successful read needs no first refresh.
        State = LastRefreshAt is null ? ConnectorState.RefreshRequired : ConnectorState.Connected;
        LastConnectedAt = now;
        LastError = null;
        UpdatedAt = now;
    }

    public void Disconnect(DateTimeOffset now)
    {
        EnsureTimestamp(now, nameof(now));

        if (State is ConnectorState.Available or ConnectorState.Disconnected)
        {
            throw new InvalidConnectorStateException("The connector is not connected.");
        }

        State = ConnectorState.Disconnected;
        LastDisconnectedAt = now;
        LastError = null;
        UpdatedAt = now;
    }

    public void RecordRefreshSuccess(DateTimeOffset now)
    {
        EnsureTimestamp(now, nameof(now));
        EnsureRefreshIsPossible();

        State = ConnectorState.Connected;
        LastRefreshAt = now;
        LastError = null;
        UpdatedAt = now;
    }

    public void RecordRefreshFailure(DateTimeOffset now, string reason)
    {
        EnsureTimestamp(now, nameof(now));
        EnsureRefreshIsPossible();

        var trimmed = (reason ?? string.Empty).Trim();
        if (trimmed.Length is 0 or > ErrorMaxLength)
        {
            throw new ArgumentException(
                $"A failure reason must be between 1 and {ErrorMaxLength} characters.",
                nameof(reason));
        }

        State = ConnectorState.Error;
        LastError = trimmed;
        UpdatedAt = now;
    }

    private void EnsureRefreshIsPossible()
    {
        if (State is ConnectorState.Available or ConnectorState.Disconnected)
        {
            throw new InvalidConnectorStateException("Connect the connector before refreshing it.");
        }
    }

    private static void EnsureTimestamp(DateTimeOffset now, string parameterName)
    {
        if (now == default)
        {
            throw new ArgumentException("A timestamp is required.", parameterName);
        }
    }
}

namespace RetailLoyalty.Domain.Connectors;

/// <summary>
/// Lifecycle of a demo retailer connection. A connection is simulated: no real
/// retailer account exists behind any of these states.
/// </summary>
public enum ConnectorState
{
    /// <summary>Known to the platform, never connected.</summary>
    Available,

    /// <summary>Connected, and the catalogue has been read at least once.</summary>
    Connected,

    /// <summary>Connected, but no catalogue has been read yet.</summary>
    RefreshRequired,

    /// <summary>The last refresh failed. A retry is safe.</summary>
    Error,

    /// <summary>The account disconnected the connector.</summary>
    Disconnected,
}

using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Application.Connectors;

/// <summary>A connector and its current lifecycle state for one retailer.</summary>
public sealed record ConnectorStatusView(
    string Key,
    string DisplayName,
    ConnectorCapability Capabilities,
    ConnectorState State,
    bool Simulated,
    DateTimeOffset? LastRefreshAt,
    string? LastError);

/// <summary>One refresh attempt, newest first in the run list.</summary>
public sealed record ConnectorRunView(
    DateTimeOffset StartedAt,
    DateTimeOffset FinishedAt,
    ConnectorRunOutcome Outcome,
    int ItemCount,
    string? FailureReason,
    bool SafeToRetry);

/// <summary>The state and the new run after a refresh attempt.</summary>
public sealed record ConnectorRefreshView(ConnectorStatusView Status, ConnectorRunView Run);

internal static class ConnectorViews
{
    public static ConnectorStatusView Create(IRetailerConnector connector, RetailerConnection? connection) =>
        connection is null
            ? new ConnectorStatusView(
                connector.Descriptor.Key,
                connector.Descriptor.DisplayName,
                connector.Descriptor.Capabilities,
                ConnectorState.Available,
                connector.Descriptor.IsSimulated,
                LastRefreshAt: null,
                LastError: null)
            : new ConnectorStatusView(
                connector.Descriptor.Key,
                connector.Descriptor.DisplayName,
                connector.Descriptor.Capabilities,
                connection.State,
                connector.Descriptor.IsSimulated,
                connection.LastRefreshAt,
                connection.LastError);

    public static ConnectorRunView Create(ConnectorRun run) =>
        new(run.StartedAt, run.FinishedAt, run.Outcome, run.ItemCount, run.FailureReason, run.SafeToRetry);

    /// <summary>Finds a connector for this retailer, or reports it as not found.</summary>
    public static IRetailerConnector RequireConnector(
        IRetailerConnectorRegistry connectors,
        Guid retailerId,
        string connectorKey)
    {
        var connector = connectors.FindByKey(connectorKey);
        return connector is not null && connector.Descriptor.RetailerId == retailerId
            ? connector
            : throw new NotFoundException("No connector with that key belongs to this retailer.");
    }
}

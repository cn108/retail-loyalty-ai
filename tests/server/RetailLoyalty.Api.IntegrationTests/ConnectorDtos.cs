namespace RetailLoyalty.Api.IntegrationTests;

// Response shapes for the connector endpoints. Enums arrive as names.
internal sealed record ConnectorStatusDto(
    string Key,
    string DisplayName,
    string Capabilities,
    string State,
    bool Simulated,
    DateTimeOffset? LastRefreshAt,
    string? LastError);

internal sealed record ConnectorRunDto(
    DateTimeOffset StartedAt,
    DateTimeOffset FinishedAt,
    string Outcome,
    int ItemCount,
    string? FailureReason,
    bool SafeToRetry);

internal sealed record ConnectorRefreshDto(ConnectorStatusDto Status, ConnectorRunDto Run);

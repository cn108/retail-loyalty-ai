namespace RetailLoyalty.Domain.Connectors;

/// <summary>
/// The requested action is not allowed in the current connector state, for example a
/// refresh before the connector is connected.
/// </summary>
public sealed class InvalidConnectorStateException(string message) : Exception(message);

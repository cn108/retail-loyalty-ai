namespace RetailLoyalty.Domain.Connectors;

/// <summary>
/// What a retailer connector can supply. The demo connectors declare their limits
/// so the application does not ask for data a connector does not have.
/// </summary>
[Flags]
public enum ConnectorCapability
{
    None = 0,
    Catalogue = 1,
    Inventory = 2,
    Promotions = 4,
    PurchaseHistory = 8,
}

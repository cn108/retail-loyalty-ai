using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Connectors;
using RetailLoyalty.Infrastructure.Persistence.Seed;

namespace RetailLoyalty.Infrastructure.Connectors.Simulated;

/// <summary>
/// Simulated supermarket connector for Northgate Market. The data is synthetic and
/// matches nothing in a real shop.
/// </summary>
public sealed class NorthgateConnector(IClock clock)
    : SimulatedRetailerConnector(CreateDescriptor(), clock)
{
    public const string ConnectorKey = "northgate-market";

    private static readonly CatalogueLine[] Catalogue =
    [
        new("5060000000016", "Harbour Mill Porridge Oats", "Harbour Mill", "Breakfast", "1 kg", 2.15m),
        new("5060000000023", "Northgate Semi-Skimmed Milk", "Northgate Market", "Dairy", "2 l", 1.45m),
        new("5060000000030", "Cafe Verde Ground Coffee", "Cafe Verde", "Hot drinks", "227 g", 4.75m),
        new("5060000000047", "Orchard Gold Apple Juice", "Orchard Gold", "Drinks", "1 l", 2.30m),
        new("5060000000054", "Seaside Kitchen Tomato Soup", "Seaside Kitchen", "Tinned goods", "400 g", 1.10m),
        new("5060000000061", "Cleanway Washing-Up Liquid", "Cleanway", "Household", "500 ml", 1.85m),
    ];

    protected override IReadOnlyList<CatalogueLine> Lines => Catalogue;

    private static RetailerConnectorDescriptor CreateDescriptor() => RetailerConnectorDescriptor.CreateSimulated(
        ConnectorKey,
        DemoDataSeeder.NorthgateRetailerId,
        "Northgate Market",
        ConnectorCapability.Catalogue | ConnectorCapability.Inventory | ConnectorCapability.Promotions);
}

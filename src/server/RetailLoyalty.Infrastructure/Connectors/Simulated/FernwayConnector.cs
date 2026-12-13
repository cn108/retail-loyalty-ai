using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Connectors;
using RetailLoyalty.Infrastructure.Persistence.Seed;

namespace RetailLoyalty.Infrastructure.Connectors.Simulated;

/// <summary>
/// Simulated pharmacy and home connector for Fernway. It has no promotions feed,
/// which the capability model makes visible instead of hiding.
/// </summary>
public sealed class FernwayConnector(IClock clock)
    : SimulatedRetailerConnector(CreateDescriptor(), clock)
{
    public const string ConnectorKey = "fernway-pharmacy-home";

    private static readonly CatalogueLine[] Catalogue =
    [
        new("5060000000115", "Fernway Paracetamol 500 mg", "Fernway", "Pharmacy", "16 tablets", 1.35m),
        new("5060000000122", "Fernway Vitamin D3 1000 IU", "Fernway", "Pharmacy", "60 capsules", 4.20m),
        new("5060000000139", "Pureline Cotton Wool Pads", "Pureline", "Home", "100 pads", 1.70m),
        new("5060000000146", "WarmNest Bed Socks", "WarmNest", "Home", "one pair", 3.99m),
        new("5060000000153", "FreshFold Laundry Powder", "FreshFold", "Household", "1.5 kg", 5.25m),
    ];

    protected override IReadOnlyList<CatalogueLine> Lines => Catalogue;

    private static RetailerConnectorDescriptor CreateDescriptor() => RetailerConnectorDescriptor.CreateSimulated(
        ConnectorKey,
        DemoDataSeeder.FernwayRetailerId,
        "Fernway Pharmacy & Home",
        ConnectorCapability.Catalogue | ConnectorCapability.Inventory);
}

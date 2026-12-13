using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Connectors;
using RetailLoyalty.Infrastructure.Persistence.Seed;

namespace RetailLoyalty.Infrastructure.Connectors.Simulated;

/// <summary>
/// Simulated convenience-store connector for Larkspur Local. It shares one GTIN with
/// Northgate at a different price, which gives the catalogue a product to compare.
/// </summary>
public sealed class LarkspurConnector(IClock clock)
    : SimulatedRetailerConnector(CreateDescriptor(), clock)
{
    public const string ConnectorKey = "larkspur-local";

    private static readonly CatalogueLine[] Catalogue =
    [
        new("5060000000016", "Harbour Mill Porridge Oats", "Harbour Mill", "Breakfast", "1 kg", 2.40m),
        new("5060000000078", "Larkspur Farmhouse Cheddar", "Larkspur Local", "Dairy", "250 g", 3.60m),
        new("5060000000085", "Meadow Lane Free-Range Eggs", "Meadow Lane", "Chilled", "6 pack", 2.95m),
        new("5060000000092", "Sunrise Sourdough Loaf", "Sunrise Bakery", "Bakery", "650 g", 3.20m),
        new("5060000000108", "Bloom & Co. Hand Soap", "Bloom & Co.", "Household", "250 ml", 2.10m),
    ];

    protected override IReadOnlyList<CatalogueLine> Lines => Catalogue;

    private static RetailerConnectorDescriptor CreateDescriptor() => RetailerConnectorDescriptor.CreateSimulated(
        ConnectorKey,
        DemoDataSeeder.LarkspurRetailerId,
        "Larkspur Local",
        ConnectorCapability.Catalogue | ConnectorCapability.Promotions);
}

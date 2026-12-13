using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Infrastructure.Persistence.Seed;

namespace RetailLoyalty.Infrastructure.Purchases;

/// <summary>
/// Builds a fixed twelve-week synthetic history for one customer: a weekly
/// supermarket basket, a fortnightly convenience basket and a monthly pharmacy
/// basket, plus a few lines the demo cannot resolve to a catalogue product. The
/// same customer and day always give the same rows, so an import is repeatable.
/// </summary>
public sealed class SimulatedPurchaseHistorySource : ISimulatedPurchaseSource
{
    public const int Weeks = 12;

    public string SourceLabel => "Simulated purchase history (demo)";

    public IReadOnlyList<PurchaseImportRow> Create(Guid customerId, DateTimeOffset now)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("A purchase history needs a customer id.", nameof(customerId));
        }

        var today = new DateTimeOffset(now.UtcDateTime.Date, TimeSpan.Zero);
        var rows = new List<PurchaseImportRow>();

        for (var week = 0; week < Weeks; week++)
        {
            var daysAgo = week * 7;

            rows.Add(new PurchaseImportRow(
                DemoDataSeeder.NorthgateRetailerId,
                DemoDataSeeder.NorthgateHighStreetStoreId,
                Reference(customerId, "northgate", week),
                "GBP",
                today.AddDays(-daysAgo).AddHours(10),
                NorthgateBasket(week)));

            if (week % 2 == 0)
            {
                rows.Add(new PurchaseImportRow(
                    DemoDataSeeder.LarkspurRetailerId,
                    DemoDataSeeder.LarkspurVillageStoreId,
                    Reference(customerId, "larkspur", week),
                    "GBP",
                    today.AddDays(-daysAgo - 2).AddHours(16),
                    LarkspurBasket()));
            }

            if (week % 4 == 0)
            {
                rows.Add(new PurchaseImportRow(
                    DemoDataSeeder.FernwayRetailerId,
                    DemoDataSeeder.FernwayCentralStoreId,
                    Reference(customerId, "fernway", week),
                    "GBP",
                    today.AddDays(-daysAgo - 4).AddHours(11),
                    FernwayBasket()));
            }
        }

        // One product bought only once. Its own reference means a customer who
        // already imported the twelve-week baskets still receives this row, and the
        // demo can show the sparse-data state next to the predictions.
        rows.Add(new PurchaseImportRow(
            DemoDataSeeder.NorthgateRetailerId,
            DemoDataSeeder.NorthgateHighStreetStoreId,
            Reference(customerId, "northgate-oneoff", 0),
            "GBP",
            today.AddDays(-2).AddHours(12),
            [new PurchaseImportLine("Orchard Gold Apple Juice 1 l", "5060000000047", 1, 2.30m)]));

        return rows;
    }

    private static List<PurchaseImportLine> NorthgateBasket(int week)
    {
        var lines = new List<PurchaseImportLine>
        {
            new("Harbour Mill Porridge Oats 1 kg", "5060000000016", 1, 2.15m),
            new("Northgate Semi-Skimmed Milk 2 l", "5060000000023", 2, 1.45m),
            new("Cafe Verde Ground Coffee 227 g", "5060000000030", 1, 4.75m),
            new("Seaside Kitchen Tomato Soup 400 g", "5060000000054", 3, 1.10m),
        };

        // A receipt line the catalogue cannot resolve. The raw text is kept.
        if (week % 3 == 0)
        {
            lines.Add(new PurchaseImportLine("Market stall apples, loose", null, 1, 1.80m));
        }

        return lines;
    }

    private static IReadOnlyList<PurchaseImportLine> LarkspurBasket() =>
    [
        new("Harbour Mill Porridge Oats 1 kg", "5060000000016", 1, 2.40m),
        new("Larkspur Farmhouse Cheddar 250 g", "5060000000078", 1, 3.60m),
        new("Meadow Lane Free-Range Eggs 6 pack", "5060000000085", 1, 2.95m),
        new("Sunrise Sourdough Loaf 650 g", "5060000000092", 1, 3.20m),
    ];

    private static IReadOnlyList<PurchaseImportLine> FernwayBasket() =>
    [
        new("Fernway Paracetamol 500 mg 16 tablets", "5060000000115", 1, 1.35m),
        new("Pureline Cotton Wool Pads 100 pads", "5060000000139", 1, 1.70m),
    ];

    private static string Reference(Guid customerId, string retailer, int week) =>
        $"demo-{customerId:N}-{retailer}-w{week:00}";
}

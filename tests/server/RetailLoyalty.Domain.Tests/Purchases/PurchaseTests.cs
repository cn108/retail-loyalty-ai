using RetailLoyalty.Domain.Purchases;

namespace RetailLoyalty.Domain.Tests.Purchases;

/// <summary>Purchase totals, rounding rules and import batch outcomes.</summary>
public sealed class PurchaseTests
{
    private static Purchase NewPurchase() => Purchase.Create(
        Guid.NewGuid(),
        Guid.NewGuid(),
        null,
        "ref-1",
        "GBP",
        new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero),
        "Simulated purchase history (demo)",
        new DateTimeOffset(2026, 11, 2, 9, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Line_total_rounds_half_away_from_zero_and_total_reconciles()
    {
        var purchase = NewPurchase();

        var first = purchase.AddItem("Porridge", "5060000000016", null, 3, 1.005m);
        purchase.AddItem("Milk", "5060000000023", null, 2, 1.45m);

        Assert.Equal(3.02m, first.LineTotal);
        Assert.Equal(5.92m, purchase.Total);
        Assert.Equal(purchase.Items.Sum(item => item.LineTotal), purchase.Total);
    }

    [Fact]
    public void Line_rejects_a_bad_quantity_price_or_gtin()
    {
        var purchase = NewPurchase();

        Assert.Throws<ArgumentOutOfRangeException>(() => purchase.AddItem("Milk", null, null, 0, 1.45m));
        Assert.Throws<ArgumentOutOfRangeException>(() => purchase.AddItem("Milk", null, null, 1, -0.01m));
        Assert.Throws<ArgumentOutOfRangeException>(() => purchase.AddItem("Milk", null, null, 1, 1.23456m));
        Assert.Throws<ArgumentException>(() => purchase.AddItem("Milk", "5060000000017", null, 1, 1.45m));
        Assert.Throws<ArgumentException>(() => purchase.AddItem(" ", null, null, 1, 1.45m));
    }

    [Fact]
    public void Purchase_keeps_an_unresolved_line_with_its_raw_description()
    {
        var purchase = NewPurchase();

        var item = purchase.AddItem("Market stall apples, loose", null, null, 1, 1.80m);

        Assert.Null(item.CanonicalProductId);
        Assert.Null(item.Gtin);
        Assert.Equal("Market stall apples, loose", item.RawDescription);
        Assert.True(purchase.HasItems);
    }

    [Fact]
    public void Purchase_rejects_bad_reference_currency_and_dates()
    {
        var retailerId = Guid.NewGuid();
        var occurredAt = new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero);
        var importedAt = new DateTimeOffset(2026, 11, 2, 9, 0, 0, TimeSpan.Zero);

        Assert.Throws<ArgumentException>(() => Purchase.Create(
            Guid.NewGuid(), retailerId, null, " ", "GBP", occurredAt, "demo", importedAt));
        Assert.Throws<ArgumentException>(() => Purchase.Create(
            Guid.NewGuid(), retailerId, null, "ref", "gbp", occurredAt, "demo", importedAt));
        Assert.Throws<ArgumentException>(() => Purchase.Create(
            Guid.NewGuid(), retailerId, null, "ref", "GBP", default, "demo", importedAt));
        Assert.Throws<ArgumentException>(() => Purchase.Create(
            Guid.NewGuid(), retailerId, null, "ref", "GBP", occurredAt, "demo", occurredAt.AddDays(-1)));
    }

    [Fact]
    public void Import_batch_reports_succeeded_partial_and_failed()
    {
        var now = DateTimeOffset.UtcNow;

        var succeeded = ImportBatch.Create(Guid.NewGuid(), "demo", "key-1", now);
        succeeded.Complete(3, 0, [], now);
        Assert.Equal(ImportBatchStatus.Succeeded, succeeded.Status);
        Assert.Equal(3, succeeded.RowsAccepted);

        var partial = ImportBatch.Create(Guid.NewGuid(), "demo", "key-2", now);
        partial.Complete(2, 1, [(3, "A line quantity must be between 1 and 999.")], now);
        Assert.Equal(ImportBatchStatus.Partial, partial.Status);
        Assert.Equal(1, partial.RowsRejected);
        Assert.Equal(3, partial.RowsAccepted);
        Assert.Single(partial.Issues);

        var failed = ImportBatch.Create(Guid.NewGuid(), "demo", "key-3", now);
        failed.Complete(0, 0, [(1, "No lines.")], now);
        Assert.Equal(ImportBatchStatus.Failed, failed.Status);
    }

    [Fact]
    public void Import_batch_rejects_an_empty_key()
    {
        Assert.Throws<ArgumentException>(() =>
            ImportBatch.Create(Guid.NewGuid(), "demo", " ", DateTimeOffset.UtcNow));
    }
}

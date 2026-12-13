using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Domain.Tests;

/// <summary>
/// Rules for the connector contract: GTIN check digits, product validation and the
/// descriptor that every connector must declare.
/// </summary>
public sealed class ConnectorRulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 9, 30, 0, TimeSpan.Zero);

    [Theory]
    [InlineData("96385074")]
    [InlineData("036000291452")]
    [InlineData("4006381333931")]
    [InlineData("10012345678902")]
    [InlineData("5060000000016")]
    public void Gtin_accepts_valid_check_digits(string gtin)
    {
        Assert.True(GtinRules.IsValid(gtin));
    }

    [Theory]
    [InlineData("4006381333932")]
    [InlineData("5060000000017")]
    [InlineData("1234567")]
    [InlineData("abcdefgh")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData(" 5060000000016")]
    public void Gtin_rejects_bad_codes(string? gtin)
    {
        Assert.False(GtinRules.IsValid(gtin));
    }

    [Fact]
    public void Product_carries_the_source_label_and_timestamp()
    {
        var product = Create();

        Assert.Equal("5060000000016", product.Gtin);
        Assert.Equal("Simulated source: Northgate Market", product.SourceLabel);
        Assert.Equal(Now, product.SourceTimestamp);
        Assert.Equal("GBP", product.Currency);
    }

    [Fact]
    public void Product_rejects_a_bad_gtin()
    {
        var exception = Assert.Throws<ArgumentException>(() => Create(gtin: "5060000000017"));

        Assert.Contains("GTIN", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Product_rejects_an_empty_name()
    {
        var exception = Assert.Throws<ArgumentException>(() => Create(name: " "));

        Assert.Contains("product name", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Product_rejects_an_empty_brand()
    {
        Assert.Throws<ArgumentException>(() => Create(brand: ""));
    }

    [Fact]
    public void Product_rejects_an_empty_category()
    {
        Assert.Throws<ArgumentException>(() => Create(category: ""));
    }

    [Fact]
    public void Product_rejects_an_empty_unit()
    {
        Assert.Throws<ArgumentException>(() => Create(unit: ""));
    }

    [Fact]
    public void Product_rejects_a_bad_currency()
    {
        var exception = Assert.Throws<ArgumentException>(() => Create(currency: "gbp"));

        Assert.Contains("currency", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Product_rejects_an_empty_source_label()
    {
        var exception = Assert.Throws<ArgumentException>(() => Create(sourceLabel: " "));

        Assert.Contains("source label", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Product_rejects_a_missing_timestamp()
    {
        Assert.Throws<ArgumentException>(() => Create(sourceTimestamp: default(DateTimeOffset)));
    }

    [Fact]
    public void Product_rejects_a_negative_price()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(price: -0.01m));
    }

    [Fact]
    public void Product_rejects_a_price_with_three_decimals()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(price: 1.999m));
    }

    [Fact]
    public void Descriptor_marks_the_connector_as_simulated()
    {
        var descriptor = RetailerConnectorDescriptor.CreateSimulated(
            "northgate-market",
            Guid.NewGuid(),
            "Northgate Market",
            ConnectorCapability.Catalogue | ConnectorCapability.Inventory);

        Assert.True(descriptor.IsSimulated);
        Assert.Equal("northgate-market", descriptor.Key);
        Assert.True(descriptor.Capabilities.HasFlag(ConnectorCapability.Catalogue));
        Assert.False(descriptor.Capabilities.HasFlag(ConnectorCapability.Promotions));
    }

    [Theory]
    [InlineData("", "Northgate Market")]
    [InlineData("NORTHGATE", "Northgate Market")]
    [InlineData("northgate_market", "Northgate Market")]
    [InlineData("ab", "Northgate Market")]
    [InlineData("northgate-market", "")]
    public void Descriptor_rejects_bad_identity(string key, string displayName)
    {
        Assert.Throws<ArgumentException>(() => RetailerConnectorDescriptor.CreateSimulated(
            key,
            Guid.NewGuid(),
            displayName,
            ConnectorCapability.Catalogue));
    }

    [Fact]
    public void Descriptor_rejects_an_empty_retailer_id()
    {
        Assert.Throws<ArgumentException>(() => RetailerConnectorDescriptor.CreateSimulated(
            "northgate-market",
            Guid.Empty,
            "Northgate Market",
            ConnectorCapability.Catalogue));
    }

    [Fact]
    public void Descriptor_requires_the_catalogue_capability()
    {
        Assert.Throws<ArgumentException>(() => RetailerConnectorDescriptor.CreateSimulated(
            "northgate-market",
            Guid.NewGuid(),
            "Northgate Market",
            ConnectorCapability.Inventory));
    }

    private static ConnectorProduct Create(
        string gtin = "5060000000016",
        string name = "Harbour Mill Porridge Oats",
        string brand = "Harbour Mill",
        string category = "Breakfast",
        string unit = "1 kg",
        decimal price = 2.15m,
        string currency = "GBP",
        string sourceLabel = "Simulated source: Northgate Market",
        DateTimeOffset? sourceTimestamp = null) =>
        ConnectorProduct.Create(
            gtin,
            name,
            brand,
            category,
            unit,
            price,
            currency,
            sourceLabel,
            sourceTimestamp ?? Now);
}

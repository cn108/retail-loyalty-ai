using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Connectors;
using RetailLoyalty.Infrastructure.Connectors.Simulated;

namespace RetailLoyalty.Infrastructure.Tests;

/// <summary>
/// Contract tests for the three simulated retailer connectors (W3). Every value is
/// fixed data, so these tests must not depend on the clock, the network or a database.
/// </summary>
public sealed class SimulatedConnectorTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 9, 30, 0, TimeSpan.Zero);

    private static IRetailerConnector[] CreateConnectors() =>
    [
        new NorthgateConnector(new FixedClock(Now)),
        new LarkspurConnector(new FixedClock(Now)),
        new FernwayConnector(new FixedClock(Now)),
    ];

    [Theory]
    [InlineData(NorthgateConnector.ConnectorKey)]
    [InlineData(LarkspurConnector.ConnectorKey)]
    [InlineData(FernwayConnector.ConnectorKey)]
    public async Task Each_connector_publishes_a_labelled_and_valid_catalogue(string key)
    {
        var connector = CreateConnectors().Single(candidate => candidate.Descriptor.Key == key);

        var snapshot = await connector.FetchCatalogueAsync(CancellationToken.None);

        Assert.True(snapshot.IsSimulated);
        Assert.Equal(key, snapshot.ConnectorKey);
        Assert.Equal(connector.Descriptor.RetailerId, snapshot.RetailerId);
        Assert.Equal(Now, snapshot.RetrievedAt);
        Assert.True(snapshot.Items.Count >= 3);
        Assert.Equal(snapshot.Items.Count, snapshot.Items.Select(item => item.Gtin).Distinct().Count());

        foreach (var item in snapshot.Items)
        {
            Assert.True(GtinRules.IsValid(item.Gtin), $"Bad GTIN: {item.Gtin}");
            Assert.Equal("GBP", item.Currency);
            Assert.True(item.Price >= 0);
            Assert.False(string.IsNullOrWhiteSpace(item.Unit));
            Assert.Equal(Now, item.SourceTimestamp);
            Assert.Contains("simulated", item.SourceLabel, StringComparison.OrdinalIgnoreCase);
            Assert.Contains(connector.Descriptor.DisplayName, item.SourceLabel, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData(NorthgateConnector.ConnectorKey)]
    [InlineData(LarkspurConnector.ConnectorKey)]
    [InlineData(FernwayConnector.ConnectorKey)]
    public async Task Catalogue_is_deterministic_across_calls(string key)
    {
        var connector = CreateConnectors().Single(candidate => candidate.Descriptor.Key == key);

        var first = await connector.FetchCatalogueAsync(CancellationToken.None);
        var second = await connector.FetchCatalogueAsync(CancellationToken.None);

        Assert.Equal(first.RetrievedAt, second.RetrievedAt);
        Assert.Equal(first.Items, second.Items);
    }

    [Fact]
    public async Task Retailers_share_one_gtin_at_different_prices()
    {
        var northgate = await new NorthgateConnector(new FixedClock(Now))
            .FetchCatalogueAsync(CancellationToken.None);
        var larkspur = await new LarkspurConnector(new FixedClock(Now))
            .FetchCatalogueAsync(CancellationToken.None);

        var shared = northgate.Items.Single(item => item.Gtin == "5060000000016");
        var sameProduct = Assert.Single(larkspur.Items, item => item.Gtin == "5060000000016");

        Assert.Equal(shared.Name, sameProduct.Name);
        Assert.NotEqual(shared.Price, sameProduct.Price);
    }

    [Fact]
    public async Task Fetch_honours_a_cancelled_token()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new NorthgateConnector(new FixedClock(Now)).FetchCatalogueAsync(cancellation.Token));
    }

    [Fact]
    public void Registry_finds_each_connector_by_key_and_retailer()
    {
        var connectors = CreateConnectors();
        var registry = new SimulatedRetailerConnectorRegistry(connectors);

        Assert.Equal(3, registry.All.Count);
        Assert.Equal(3, connectors.Select(connector => connector.Descriptor.RetailerId).Distinct().Count());

        foreach (var connector in connectors)
        {
            Assert.Same(connector, registry.FindByKey(connector.Descriptor.Key));
            Assert.Same(connector, registry.FindByRetailerId(connector.Descriptor.RetailerId));
            Assert.True(connector.Descriptor.Capabilities.HasFlag(ConnectorCapability.Catalogue));
        }

        Assert.Null(registry.FindByKey("missing-connector"));
        Assert.Null(registry.FindByRetailerId(Guid.NewGuid()));
    }

    [Fact]
    public void Registry_rejects_a_duplicate_key_or_retailer()
    {
        var northgate = new NorthgateConnector(new FixedClock(Now));

        Assert.Throws<InvalidOperationException>(() =>
            new SimulatedRetailerConnectorRegistry([northgate, northgate]));
    }

    [Fact]
    public void Registry_needs_at_least_one_connector()
    {
        Assert.Throws<InvalidOperationException>(() =>
            new SimulatedRetailerConnectorRegistry([]));
    }

    [Fact]
    public void Capabilities_differ_between_the_demo_retailers()
    {
        var connectors = CreateConnectors();
        var northgate = connectors.Single(c => c.Descriptor.Key == NorthgateConnector.ConnectorKey);
        var larkspur = connectors.Single(c => c.Descriptor.Key == LarkspurConnector.ConnectorKey);
        var fernway = connectors.Single(c => c.Descriptor.Key == FernwayConnector.ConnectorKey);

        Assert.True(northgate.Descriptor.Capabilities.HasFlag(ConnectorCapability.Inventory));
        Assert.False(larkspur.Descriptor.Capabilities.HasFlag(ConnectorCapability.Inventory));
        Assert.False(fernway.Descriptor.Capabilities.HasFlag(ConnectorCapability.Promotions));
    }

    private sealed class FixedClock(DateTimeOffset now) : IClock
    {
        public DateTimeOffset UtcNow { get; } = now;
    }
}

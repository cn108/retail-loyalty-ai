using RetailLoyalty.Domain.Connectors;

namespace RetailLoyalty.Domain.Tests;

/// <summary>
/// The connector lifecycle in W3: available, connected, refresh required, error and
/// disconnected, plus the run record that each refresh writes.
/// </summary>
public sealed class RetailerConnectionTests
{
    private static readonly Guid Retailer = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly DateTimeOffset Start = new(2026, 12, 13, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Later = Start.AddMinutes(30);

    [Fact]
    public void New_connection_is_available_and_simulated()
    {
        var connection = NewConnection();

        Assert.Equal(ConnectorState.Available, connection.State);
        Assert.True(connection.IsSimulated);
        Assert.Equal(Start, connection.CreatedAt);
        Assert.Equal(Start, connection.UpdatedAt);
        Assert.Null(connection.LastRefreshAt);
        Assert.Null(connection.LastError);
    }

    [Fact]
    public void Connect_moves_to_refresh_required_before_the_first_read()
    {
        var connection = NewConnection();

        connection.Connect(Later);

        Assert.Equal(ConnectorState.RefreshRequired, connection.State);
        Assert.Equal(Later, connection.LastConnectedAt);
        Assert.Equal(Later, connection.UpdatedAt);
    }

    [Fact]
    public void Successful_refresh_moves_to_connected()
    {
        var connection = NewConnection();
        connection.Connect(Start);

        connection.RecordRefreshSuccess(Later);

        Assert.Equal(ConnectorState.Connected, connection.State);
        Assert.Equal(Later, connection.LastRefreshAt);
        Assert.Null(connection.LastError);
    }

    [Fact]
    public void Failure_sets_error_and_the_next_success_clears_it()
    {
        var connection = NewConnection();
        connection.Connect(Start);

        connection.RecordRefreshFailure(Start.AddMinutes(5), "Simulated upstream failure.");
        Assert.Equal(ConnectorState.Error, connection.State);
        Assert.Equal("Simulated upstream failure.", connection.LastError);

        connection.RecordRefreshSuccess(Later);
        Assert.Equal(ConnectorState.Connected, connection.State);
        Assert.Null(connection.LastError);
        Assert.Equal(Later, connection.LastRefreshAt);
    }

    [Fact]
    public void Disconnect_keeps_the_last_successful_refresh()
    {
        var connection = NewConnection();
        connection.Connect(Start);
        connection.RecordRefreshSuccess(Start.AddMinutes(1));

        connection.Disconnect(Later);

        Assert.Equal(ConnectorState.Disconnected, connection.State);
        Assert.Equal(Later, connection.LastDisconnectedAt);
        Assert.Equal(Start.AddMinutes(1), connection.LastRefreshAt);
    }

    [Fact]
    public void Reconnect_after_a_successful_read_goes_straight_to_connected()
    {
        var connection = NewConnection();
        connection.Connect(Start);
        connection.RecordRefreshSuccess(Start.AddMinutes(1));
        connection.Disconnect(Start.AddMinutes(2));

        connection.Connect(Later);

        Assert.Equal(ConnectorState.Connected, connection.State);
    }

    [Fact]
    public void Connect_twice_is_refused()
    {
        var connection = NewConnection();
        connection.Connect(Start);

        Assert.Throws<InvalidConnectorStateException>(() => connection.Connect(Later));
    }

    [Fact]
    public void Disconnect_before_connecting_is_refused()
    {
        var connection = NewConnection();

        Assert.Throws<InvalidConnectorStateException>(() => connection.Disconnect(Later));
    }

    [Fact]
    public void Disconnect_twice_is_refused()
    {
        var connection = NewConnection();
        connection.Connect(Start);
        connection.Disconnect(Later);

        Assert.Throws<InvalidConnectorStateException>(() => connection.Disconnect(Later));
    }

    [Fact]
    public void Disconnected_connection_cannot_refresh()
    {
        var connection = NewConnection();
        connection.Connect(Start);
        connection.Disconnect(Later);

        Assert.Throws<InvalidConnectorStateException>(() => connection.RecordRefreshSuccess(Later));
        Assert.Throws<InvalidConnectorStateException>(() =>
            connection.RecordRefreshFailure(Later, "Not connected."));
    }

    [Fact]
    public void Available_connection_cannot_refresh()
    {
        var connection = NewConnection();

        Assert.Throws<InvalidConnectorStateException>(() => connection.RecordRefreshSuccess(Later));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Failure_needs_a_reason(string reason)
    {
        var connection = NewConnection();
        connection.Connect(Start);

        Assert.Throws<ArgumentException>(() => connection.RecordRefreshFailure(Later, reason));
    }

    [Fact]
    public void Create_rejects_an_empty_retailer_or_bad_key()
    {
        Assert.Throws<ArgumentException>(() =>
            RetailerConnection.CreateSimulated(Guid.Empty, "northgate-market", Start));
        Assert.Throws<ArgumentException>(() =>
            RetailerConnection.CreateSimulated(Retailer, "Northgate Market", Start));
    }

    [Fact]
    public void Successful_run_records_the_item_count()
    {
        var run = ConnectorRun.Succeeded(Retailer, "northgate-market", Start, Later, 6);

        Assert.Equal(ConnectorRunOutcome.Succeeded, run.Outcome);
        Assert.Equal(6, run.ItemCount);
        Assert.Null(run.FailureReason);
        Assert.True(run.SafeToRetry);
    }

    [Fact]
    public void Failed_run_is_safe_to_retry()
    {
        var run = ConnectorRun.Failed(Retailer, "northgate-market", Start, Later, "Simulated failure.");

        Assert.Equal(ConnectorRunOutcome.Failed, run.Outcome);
        Assert.Equal(0, run.ItemCount);
        Assert.Equal("Simulated failure.", run.FailureReason);
        Assert.True(run.SafeToRetry);
    }

    [Fact]
    public void Run_rejects_a_finish_before_the_start()
    {
        Assert.Throws<ArgumentException>(() =>
            ConnectorRun.Succeeded(Retailer, "northgate-market", Later, Start, 1));
    }

    [Fact]
    public void Run_rejects_a_negative_item_count()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ConnectorRun.Succeeded(Retailer, "northgate-market", Start, Later, -1));
    }

    [Fact]
    public void Run_rejects_an_empty_failure_reason()
    {
        Assert.Throws<ArgumentException>(() =>
            ConnectorRun.Failed(Retailer, "northgate-market", Start, Later, " "));
    }

    private static RetailerConnection NewConnection() =>
        RetailerConnection.CreateSimulated(Retailer, "northgate-market", Start);
}

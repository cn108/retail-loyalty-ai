using RetailLoyalty.Application.Abstractions;

namespace RetailLoyalty.Infrastructure.Connectors;

/// <summary>The system clock, in UTC.</summary>
internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

using RetailLoyalty.Application.Retailers;

namespace RetailLoyalty.Application.Abstractions;

/// <summary>Reads retailer tenant data for the retailer workspace.</summary>
public interface IRetailerWorkspaceReader
{
    Task<RetailerWorkspaceView?> FindAsync(Guid retailerId, CancellationToken cancellationToken);

    Task<int> CountAsync(CancellationToken cancellationToken);
}

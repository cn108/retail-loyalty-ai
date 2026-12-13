using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Retailers;
using RetailLoyalty.Infrastructure.Persistence;

namespace RetailLoyalty.Infrastructure.Retailers;

internal sealed class RetailerWorkspaceStore(RetailLoyaltyDbContext db) : IRetailerWorkspaceReader
{
    public async Task<RetailerWorkspaceView?> FindAsync(Guid retailerId, CancellationToken cancellationToken)
    {
        var retailer = await db.Retailers
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Id == retailerId, cancellationToken)
            .ConfigureAwait(false);

        return retailer is null
            ? null
            : new RetailerWorkspaceView(
                retailer.Id,
                retailer.Name,
                retailer.IsSimulated,
                retailer.CreatedAt);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken) =>
        db.Retailers.CountAsync(cancellationToken);
}

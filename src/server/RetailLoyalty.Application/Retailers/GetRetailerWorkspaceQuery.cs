using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Identity;

namespace RetailLoyalty.Application.Retailers;

/// <summary>Retailer workspace summary for the signed-in administrator.</summary>
public sealed record RetailerWorkspaceView(
    Guid RetailerId,
    string RetailerName,
    bool Simulated,
    DateTimeOffset CreatedAt);

/// <summary>
/// Returns a retailer workspace. The role must be RetailerAdmin and the retailer
/// tenant claim must match the requested retailer, so staff cannot read another
/// retailer's data by changing the id.
/// </summary>
public sealed class GetRetailerWorkspaceQuery(
    ICurrentUser currentUser,
    IRetailerWorkspaceReader reader)
{
    public async Task<RetailerWorkspaceView> HandleAsync(Guid requestedRetailerId, CancellationToken cancellationToken)
    {
        if (!currentUser.IsInRole(DemoRoles.RetailerAdmin))
        {
            throw new ForbiddenAccessException("A retailer administrator role is required.");
        }

        if (currentUser.RetailerId is null)
        {
            throw new ForbiddenAccessException("This account has no retailer tenant.");
        }

        if (currentUser.RetailerId.Value != requestedRetailerId)
        {
            throw new ForbiddenAccessException("This retailer tenant is not yours.");
        }

        return await reader.FindAsync(requestedRetailerId, cancellationToken)
            ?? throw new NotFoundException("Retailer workspace not found.");
    }
}

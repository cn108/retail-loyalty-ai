using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Identity;

namespace RetailLoyalty.Application.Common;

/// <summary>
/// The single tenant rule for retailer staff: an administrator role, a retailer
/// claim, and a requested retailer that matches that claim. The id in the request
/// is never the authority.
/// </summary>
internal static class RetailerScope
{
    public static void Ensure(ICurrentUser currentUser, Guid retailerId)
    {
        if (!currentUser.IsInRole(DemoRoles.RetailerAdmin))
        {
            throw new ForbiddenAccessException("A retailer administrator role is required.");
        }

        if (currentUser.RetailerId is null)
        {
            throw new ForbiddenAccessException("This account has no retailer tenant.");
        }

        if (currentUser.RetailerId.Value != retailerId)
        {
            throw new ForbiddenAccessException("This retailer tenant is not yours.");
        }
    }
}

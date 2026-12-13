using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Identity;

namespace RetailLoyalty.Application.Common;

/// <summary>
/// The single customer rule: the caller must hold the customer role, and the
/// customer id always comes from the authentication ticket.
/// </summary>
public static class CustomerScope
{
    public static Guid Ensure(ICurrentUser currentUser)
    {
        if (currentUser.IsInRole(DemoRoles.Customer) && currentUser.UserId is { } customerId)
        {
            return customerId;
        }

        throw new ForbiddenAccessException("This data belongs to a customer account.");
    }
}

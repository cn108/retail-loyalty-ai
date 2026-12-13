using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using RetailLoyalty.Domain.Identity;

namespace RetailLoyalty.Infrastructure.Persistence.Identity;

/// <summary>
/// Adds the claims the application authorises against: role claims from Identity,
/// plus the display name and, for retailer staff, the retailer tenant id.
/// </summary>
public sealed class ApplicationUserClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole<Guid>>(userManager, roleManager, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user).ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(user.DisplayName))
        {
            identity.AddClaim(new Claim(DemoRoles.DisplayNameClaimType, user.DisplayName));
        }

        if (user.RetailerId is { } retailerId)
        {
            identity.AddClaim(new Claim(DemoRoles.RetailerClaimType, retailerId.ToString()));
        }

        return identity;
    }
}

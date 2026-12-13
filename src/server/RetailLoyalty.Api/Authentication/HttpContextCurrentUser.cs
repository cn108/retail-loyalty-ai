using System.Security.Claims;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Domain.Identity;

namespace RetailLoyalty.Api.Authentication;

/// <summary>
/// Reads the caller from the authentication ticket only. A user id or retailer id
/// in a request body, route or query string is never used as authority.
/// </summary>
public sealed class HttpContextCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid? UserId => TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier));

    public Guid? RetailerId => TryParse(Principal?.FindFirstValue(DemoRoles.RetailerClaimType));

    public string? DisplayName => Principal?.FindFirstValue(DemoRoles.DisplayNameClaimType);

    public string? Email => Principal?.FindFirstValue(ClaimTypes.Email);

    public bool IsInRole(string role) => Principal?.IsInRole(role) == true;

    private static Guid? TryParse(string? value) =>
        Guid.TryParse(value, out var parsed) ? parsed : null;
}

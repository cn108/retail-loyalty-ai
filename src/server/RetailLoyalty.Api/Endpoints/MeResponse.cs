using RetailLoyalty.Application.Abstractions;

namespace RetailLoyalty.Api.Endpoints;

/// <summary>The signed-in user, as the web client needs it.</summary>
public sealed record MeResponse(
    Guid UserId,
    string Email,
    string DisplayName,
    string[] Roles,
    Guid? RetailerId,
    string? RetailerName,
    bool Simulated);

/// <summary>Builds <see cref="MeResponse"/> from claims and the application stores.</summary>
public static class MeResponseFactory
{
    public const string DemoLabel = "Simulated demo account";

    public static async Task<MeResponse?> CreateAsync(
        ICurrentUser currentUser,
        ICustomerProfileReader profiles,
        IRetailerWorkspaceReader retailers,
        CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is not { } userId)
        {
            return null;
        }

        var profile = await profiles.FindAsync(userId, cancellationToken).ConfigureAwait(false);
        var retailer = currentUser.RetailerId is { } retailerId
            ? await retailers.FindAsync(retailerId, cancellationToken).ConfigureAwait(false)
            : null;

        return new MeResponse(
            userId,
            currentUser.Email ?? string.Empty,
            profile?.DisplayName ?? currentUser.DisplayName ?? string.Empty,
            RolesFor(currentUser),
            currentUser.RetailerId,
            retailer?.RetailerName,
            Simulated: true);
    }

    private static string[] RolesFor(ICurrentUser currentUser) =>
        Domain.Identity.DemoRoles.All.Where(currentUser.IsInRole).ToArray();
}

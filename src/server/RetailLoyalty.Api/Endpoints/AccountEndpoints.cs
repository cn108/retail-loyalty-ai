using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Customers;
using RetailLoyalty.Application.Retailers;

namespace RetailLoyalty.Api.Endpoints;

/// <summary>Signed-in user and role-scoped endpoints (slice 2).</summary>
public static class AccountEndpoints
{
    public const string CustomerOnly = "CustomerOnly";
    public const string RetailerAdminOnly = "RetailerAdminOnly";
    public const string PlatformAdminOnly = "PlatformAdminOnly";

    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/me", async (
                ICurrentUser currentUser,
                ICustomerProfileReader profiles,
                IRetailerWorkspaceReader retailers,
                CancellationToken cancellationToken) =>
            {
                var me = await MeResponseFactory.CreateAsync(currentUser, profiles, retailers, cancellationToken);
                return me is null ? Results.Unauthorized() : Results.Ok(me);
            })
            .RequireAuthorization()
            .WithTags("Profile")
            .WithSummary("Returns the signed-in user, roles and retailer tenant.");

        // Deliberately takes an id so that id substitution can be tested and denied.
        app.MapGet("/api/v1/customers/{customerId:guid}", async (
                Guid customerId,
                GetCustomerProfileQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(customerId, cancellationToken)))
            .RequireAuthorization(CustomerOnly)
            .WithTags("Profile")
            .WithSummary("Returns the caller's own customer profile. Another customer's id is refused.");

        app.MapGet("/api/v1/admin/retailer/{retailerId:guid}/workspace", async (
                Guid retailerId,
                GetRetailerWorkspaceQuery query,
                CancellationToken cancellationToken) =>
                Results.Ok(await query.HandleAsync(retailerId, cancellationToken)))
            .RequireAuthorization(RetailerAdminOnly)
            .WithTags("Retailer admin")
            .WithSummary("Returns the caller's own retailer workspace. Another tenant is refused.");

        app.MapGet("/api/v1/platform/status", async (
                IHostEnvironment environment,
                IRetailerWorkspaceReader retailers,
                CancellationToken cancellationToken) =>
            {
                var count = await retailers.CountAsync(cancellationToken);
                return Results.Ok(new
                {
                    environment = environment.EnvironmentName,
                    dataMode = "simulated-demo",
                    retailers = count,
                });
            })
            .RequireAuthorization(PlatformAdminOnly)
            .WithTags("Platform admin")
            .WithSummary("Demo environment status for the platform administrator.");

        return app;
    }
}

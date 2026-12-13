using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using RetailLoyalty.Api.Authentication;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Audit;
using RetailLoyalty.Domain.Identity;
using RetailLoyalty.Infrastructure.Persistence.Identity;

namespace RetailLoyalty.Api.Endpoints;

public sealed record RegisterRequest(string Email, string Password, string DisplayName);

public sealed record SignInRequest(string Email, string Password);

/// <summary>Authentication endpoints. A browser session uses an HttpOnly cookie.</summary>
public static class AuthEndpoints
{
    public const string RateLimitPolicy = "auth";

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/auth")
            .WithTags("Auth")
            .RequireRateLimiting(RateLimitPolicy);

        group.MapGet("/csrf", (HttpContext context, IAntiforgery antiforgery) =>
            {
                var tokens = antiforgery.GetAndStoreTokens(context);
                return Results.Ok(new { token = tokens.RequestToken });
            })
            .AllowAnonymous()
            .WithSummary("Returns an anti-forgery token for state-changing requests.");

        group.MapPost("/register", async (
                RegisterRequest request,
                UserManager<ApplicationUser> users,
                SignInManager<ApplicationUser> signInManager,
                ICustomerProfileWriter profiles,
                IAuditWriter audit,
                ICurrentUser currentUser,
                ICustomerProfileReader profileReader,
                IRetailerWorkspaceReader retailers,
                HttpContext context,
                CancellationToken cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                {
                    throw new ValidationFailedException("Email and password are required.");
                }

                var email = request.Email.Trim();
                var displayName = string.IsNullOrWhiteSpace(request.DisplayName)
                    ? email.Split('@')[0]
                    : request.DisplayName.Trim();

                var user = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    UserName = email,
                    Email = email,
                    DisplayName = displayName,
                };

                var created = await users.CreateAsync(user, request.Password);
                if (!created.Succeeded)
                {
                    return Results.ValidationProblem(created.Errors
                        .GroupBy(error => error.Code)
                        .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray()));
                }

                var roleResult = await users.AddToRoleAsync(user, DemoRoles.Customer);
                if (!roleResult.Succeeded)
                {
                    throw new ValidationFailedException("The account was created but the customer role could not be assigned.");
                }

                await profiles.CreateAsync(user.Id, displayName, cancellationToken);
                await signInManager.SignInAsync(user, isPersistent: false);

                await audit.RecordAsync(
                    new AuditEntry(
                        AuditActions.Registered,
                        user.Id,
                        TargetType: "account",
                        TargetId: user.Id.ToString(),
                        CorrelationId: CorrelationIdOf(context)),
                    cancellationToken);

                var me = await MeResponseFactory.CreateAsync(currentUser, profileReader, retailers, cancellationToken);
                return Results.Created("/api/v1/me", me);
            })
            .AllowAnonymous()
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary("Creates a demo customer account and signs in.");

        group.MapPost("/login", async (
                SignInRequest request,
                UserManager<ApplicationUser> users,
                SignInManager<ApplicationUser> signInManager,
                IAuditWriter audit,
                ICurrentUser currentUser,
                ICustomerProfileReader profiles,
                IRetailerWorkspaceReader retailers,
                HttpContext context,
                CancellationToken cancellationToken) =>
            {
                var user = string.IsNullOrWhiteSpace(request.Email)
                    ? null
                    : await users.FindByEmailAsync(request.Email.Trim());

                var result = user is null
                    ? Microsoft.AspNetCore.Identity.SignInResult.Failed
                    : await signInManager.PasswordSignInAsync(user, request.Password ?? string.Empty, isPersistent: false, lockoutOnFailure: true);

                if (!result.Succeeded)
                {
                    await audit.RecordAsync(
                        new AuditEntry(
                            AuditActions.SignInFailed,
                            ActorUserId: user?.Id,
                            CorrelationId: CorrelationIdOf(context),
                            Summary: "Sign-in attempt rejected"),
                        cancellationToken);

                    // Generic message: do not reveal whether the account exists.
                    return Results.Problem(
                        title: "Sign-in failed.",
                        detail: "The email or password is not correct.",
                        statusCode: StatusCodes.Status401Unauthorized);
                }

                await audit.RecordAsync(
                    new AuditEntry(
                        AuditActions.SignInSucceeded,
                        user!.Id,
                        RetailerId: user.RetailerId,
                        TargetType: "account",
                        TargetId: user.Id.ToString(),
                        CorrelationId: CorrelationIdOf(context)),
                    cancellationToken);

                var me = await MeResponseFactory.CreateAsync(currentUser, profiles, retailers, cancellationToken);
                return Results.Ok(me);
            })
            .AllowAnonymous()
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary("Signs in with the demo account cookie session.");

        group.MapPost("/logout", async (
                SignInManager<ApplicationUser> signInManager,
                IAuditWriter audit,
                ICurrentUser currentUser,
                HttpContext context,
                CancellationToken cancellationToken) =>
            {
                await audit.RecordAsync(
                    new AuditEntry(
                        AuditActions.SignedOut,
                        currentUser.UserId,
                        RetailerId: currentUser.RetailerId,
                        CorrelationId: CorrelationIdOf(context)),
                    cancellationToken);

                await signInManager.SignOutAsync();
                return Results.NoContent();
            })
            .RequireAuthorization()
            .AddEndpointFilter<AntiforgeryFilter>()
            .WithSummary("Signs out and clears the session cookie.");

        return app;
    }

    internal static string? CorrelationIdOf(HttpContext context) =>
        context.Response.Headers["X-Correlation-ID"].FirstOrDefault();
}

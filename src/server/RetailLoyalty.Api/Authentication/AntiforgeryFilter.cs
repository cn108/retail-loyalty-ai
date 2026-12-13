using Microsoft.AspNetCore.Antiforgery;

namespace RetailLoyalty.Api.Authentication;

/// <summary>
/// Validates the anti-forgery token for JSON endpoints, where ASP.NET Core does not
/// validate automatically. The client reads the token from
/// <c>GET /api/v1/auth/csrf</c> and sends it in the configured header.
/// </summary>
public sealed class AntiforgeryFilter(IAntiforgery antiforgery) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        try
        {
            await antiforgery.ValidateRequestAsync(context.HttpContext);
        }
        catch (AntiforgeryValidationException)
        {
            return Results.Problem(
                title: "Anti-forgery validation failed.",
                detail: "Reload the page and try again. The request had no valid anti-forgery token.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        return await next(context);
    }
}

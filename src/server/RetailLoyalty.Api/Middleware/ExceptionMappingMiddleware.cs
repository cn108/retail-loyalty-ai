using RetailLoyalty.Application.Common;
using RetailLoyalty.Domain.Connectors;
using RetailLoyalty.Domain.Promotions;

namespace RetailLoyalty.Api.Middleware;

/// <summary>
/// Turns application exceptions into RFC 9457 problem responses. Unexpected
/// exceptions keep the default handler, which does not expose stack traces.
/// </summary>
public sealed class ExceptionMappingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ForbiddenAccessException exception)
        {
            await WriteProblemAsync(context, StatusCodes.Status403Forbidden, "Access denied.", exception.Message);
        }
        catch (NotFoundException exception)
        {
            await WriteProblemAsync(context, StatusCodes.Status404NotFound, "Not found.", exception.Message);
        }
        catch (ValidationFailedException exception)
        {
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest, "Request not valid.", exception.Message);
        }
        catch (InvalidConnectorStateException exception)
        {
            await WriteProblemAsync(
                context,
                StatusCodes.Status409Conflict,
                "Connector state does not allow this action.",
                exception.Message);
        }
        catch (InvalidPromotionStateException exception)
        {
            await WriteProblemAsync(
                context,
                StatusCodes.Status409Conflict,
                "Promotion state does not allow this action.",
                exception.Message);
        }
        catch (ArgumentException exception)
        {
            await WriteProblemAsync(
                context,
                StatusCodes.Status400BadRequest,
                "Request not valid.",
                exception.Message);
        }
    }

    private static Task WriteProblemAsync(HttpContext context, int statusCode, string title, string detail)
    {
        if (context.Response.HasStarted)
        {
            return Task.CompletedTask;
        }

        return Results.Problem(title: title, detail: detail, statusCode: statusCode).ExecuteAsync(context);
    }
}

using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RetailLoyalty.Api.Authentication;
using RetailLoyalty.Api.Endpoints;
using RetailLoyalty.Api.Middleware;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Application.Catalogue;
using RetailLoyalty.Application.Connectors;
using RetailLoyalty.Application.Customers;
using RetailLoyalty.Application.Insights;
using RetailLoyalty.Application.Promotions;
using RetailLoyalty.Application.Purchases;
using RetailLoyalty.Application.Retailers;
using RetailLoyalty.Domain.Identity;
using RetailLoyalty.Infrastructure;
using RetailLoyalty.Infrastructure.Persistence;
using RetailLoyalty.Infrastructure.Persistence.Seed;

const string WebClientCorsPolicy = "web-client";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info.Title = "Retail Loyalty Intelligence Platform API";
    document.Info.Version = "v1";
    document.Info.Description =
        "Demonstration API. All retailer connections, purchases, prices, offers and stock are simulated with synthetic data.";
    return Task.CompletedTask;
}));

// Registered here, not in the Application assembly, so that layer keeps its
// dependency-free boundary (tests/server/RetailLoyalty.Architecture.Tests).
builder.Services.AddScoped<GetCustomerProfileQuery>();
builder.Services.AddScoped<GetRetailerWorkspaceQuery>();
builder.Services.AddScoped<GetConnectorStatusQuery>();
builder.Services.AddScoped<GetConnectorRunsQuery>();
builder.Services.AddScoped<ConnectConnectorCommand>();
builder.Services.AddScoped<DisconnectConnectorCommand>();
builder.Services.AddScoped<RefreshConnectorCommand>();
builder.Services.AddScoped<GetRetailerCatalogueQuery>();
builder.Services.AddScoped<GetProductDetailQuery>();
builder.Services.AddScoped<GetPurchasesQuery>();
builder.Services.AddScoped<ImportDemoPurchasesCommand>();
builder.Services.AddScoped<GetInsightsSummaryQuery>();
builder.Services.AddScoped<GetRepeatPurchasesQuery>();
builder.Services.AddScoped<GetReplenishmentQuery>();
builder.Services.AddScoped<DismissInsightCommand>();
builder.Services.AddScoped<RestoreInsightCommand>();
builder.Services.AddScoped<GetOffersQuery>();
builder.Services.AddScoped<GetOfferQuery>();
builder.Services.AddScoped<GetSavingsSummaryQuery>();
builder.Services.AddScoped<GetRetailerPromotionsQuery>();
builder.Services.AddScoped<GetRetailerPromotionQuery>();
builder.Services.AddScoped<CreatePromotionCommand>();
builder.Services.AddScoped<UpdatePromotionCommand>();
builder.Services.AddScoped<ChangePromotionStatusCommand>();

// Enums travel as names, so a client reads "RefreshRequired" and not 3.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddPersistence();
builder.Services.AddSimulatedRetailerConnectors();
builder.Services.AddCatalogue();
builder.Services.AddPurchases();
builder.Services.AddInsights();
builder.Services.AddPromotions();
var identityBuilder = builder.Services.AddIdentityAndStores();
identityBuilder.AddSignInManager().AddDefaultTokenProviders();

builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "retail-loyalty.session";
    options.Cookie.HttpOnly = true;
    // Secure cookies need HTTPS. Local development is HTTP, so the policy follows
    // the request scheme and must be reviewed before any deployment.
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services
    .AddAuthorizationBuilder()
    .AddPolicy(AccountEndpoints.CustomerOnly, policy => policy.RequireRole(DemoRoles.Customer))
    .AddPolicy(AccountEndpoints.RetailerAdminOnly, policy => policy.RequireRole(DemoRoles.RetailerAdmin))
    .AddPolicy(AccountEndpoints.PlatformAdminOnly, policy => policy.RequireRole(DemoRoles.PlatformAdmin));

builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpContextCurrentUser>();

// Limits are configurable so a test can use a small window without weakening the
// production default (30 requests per minute per address). The values are read per
// request because test hosts add their configuration after this code runs.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy(AuthEndpoints.RateLimitPolicy, context =>
    {
        var limits = context.RequestServices
            .GetRequiredService<IConfiguration>()
            .GetSection("RateLimiting:Auth");

        return RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limits.GetValue("PermitLimit", 30),
                Window = TimeSpan.FromSeconds(limits.GetValue("WindowSeconds", 60)),
                QueueLimit = 0,
            });
    });
});

builder.Services
    .AddHealthChecks()
    .AddDbContextCheck<RetailLoyaltyDbContext>("database", tags: ["ready"]);

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://127.0.0.1:4200"];

builder.Services.AddCors(options => options.AddPolicy(WebClientCorsPolicy, policy => policy
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseMiddleware<ExceptionMappingMiddleware>();
app.UseStatusCodePages();

// Correlation id: echo the caller's id when present, otherwise create one.
app.Use(async (context, next) =>
{
    var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault();
    if (string.IsNullOrWhiteSpace(correlationId) || correlationId.Length > 100)
    {
        correlationId = Guid.NewGuid().ToString("N");
    }

    context.Response.Headers["X-Correlation-ID"] = correlationId;
    using (app.Logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
    {
        await next(context);
    }
});

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
    await next(context);
});

app.UseCors(WebClientCorsPolicy);
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

if (app.Configuration.GetValue<bool>("Demo:SeedOnStartup")
    && (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Demo")))
{
    using var seedScope = app.Services.CreateScope();
    await DemoDataSeeder.SeedAsync(seedScope.ServiceProvider);
    app.Logger.LogInformation("Demo data ensured for the current environment.");
}

app.MapOpenApi();

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false })
    .WithTags("Health")
    .WithSummary("Liveness probe. Does not touch the database.");

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
})
    .WithTags("Health")
    .WithSummary("Readiness probe. Checks the PostgreSQL connection.");

app.MapAuthEndpoints();
app.MapAccountEndpoints();
app.MapConnectorEndpoints();
app.MapCatalogueEndpoints();
app.MapPurchaseEndpoints();
app.MapInsightEndpoints();
app.MapPromotionEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    name = "Retail Loyalty Intelligence Platform API",
    status = "running",
    dataMode = "simulated-demo",
    openApi = "/openapi/v1.json",
}))
.ExcludeFromDescription();

app.Run();

/// <summary>Entry point marker for integration tests.</summary>
public partial class Program;

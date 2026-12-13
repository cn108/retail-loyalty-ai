using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RetailLoyalty.Application.Abstractions;
using RetailLoyalty.Infrastructure.Audit;
using RetailLoyalty.Infrastructure.Catalogue;
using RetailLoyalty.Infrastructure.Connectors;
using RetailLoyalty.Infrastructure.Connectors.Simulated;
using RetailLoyalty.Infrastructure.Customers;
using RetailLoyalty.Infrastructure.Insights;
using RetailLoyalty.Infrastructure.Persistence;
using RetailLoyalty.Infrastructure.Persistence.Identity;
using RetailLoyalty.Infrastructure.Promotions;
using RetailLoyalty.Infrastructure.Purchases;
using RetailLoyalty.Infrastructure.Retailers;

namespace RetailLoyalty.Infrastructure;

/// <summary>
/// Composition helpers for infrastructure adapters.
/// </summary>
public static class DependencyInjection
{
    public const string ConnectionStringName = "Default";

    /// <summary>
    /// Registers the PostgreSQL-backed application database context.
    /// </summary>
    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // The connection string is read when the context is built, not at startup.
        // A test host adds its configuration after this registration, and reading the
        // value too early made the integration tests use the development database.
        services.AddDbContext<RetailLoyaltyDbContext>((serviceProvider, options) =>
        {
            var connectionString = serviceProvider
                .GetRequiredService<IConfiguration>()
                .GetConnectionString(ConnectionStringName);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Connection string '{ConnectionStringName}' is not configured. Set ConnectionStrings__{ConnectionStringName}.");
            }

            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly(typeof(RetailLoyaltyDbContext).Assembly.FullName));
        });

        return services;
    }

    /// <summary>
    /// Registers catalogue import and read services. Import stores listings and
    /// creates canonical products by GTIN only.
    /// </summary>
    public static IServiceCollection AddCatalogue(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<ICatalogueImporter, CatalogueImporter>();
        services.AddScoped<ICatalogueReader, CatalogueReader>();

        return services;
    }

    /// <summary>
    /// Registers the purchase importer, the history reader and the fixed synthetic
    /// history source. The source is deterministic and needs no retailer account.
    /// </summary>
    public static IServiceCollection AddPurchases(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<IPurchaseImporter, PurchaseImporter>();
        services.AddScoped<IPurchaseReader, PurchaseReader>();
        services.AddSingleton<ISimulatedPurchaseSource, SimulatedPurchaseHistorySource>();

        return services;
    }

    /// <summary>
    /// Registers the repeat-purchase reader and the store for dismissed suggestions.
    /// Both calculate from stored purchases; neither calls an AI provider.
    /// </summary>
    public static IServiceCollection AddInsights(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<IInsightReader, InsightReader>();
        services.AddScoped<IInsightDismissalStore, InsightDismissalStore>();

        return services;
    }

    /// <summary>
    /// Registers promotion storage for retailer admins and the offer and savings
    /// reader for customers. Eligibility and money arithmetic are domain rules.
    /// </summary>
    public static IServiceCollection AddPromotions(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<IPromotionStore, PromotionStore>();
        services.AddScoped<IOfferReader, OfferReader>();

        return services;
    }

    /// <summary>
    /// Registers the clock and the three deterministic simulated retailer
    /// connectors. No credentials and no network access are involved.
    /// </summary>
    public static IServiceCollection AddSimulatedRetailerConnectors(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IRetailerConnector, NorthgateConnector>();
        services.AddSingleton<IRetailerConnector, LarkspurConnector>();
        services.AddSingleton<IRetailerConnector, FernwayConnector>();
        services.AddSingleton<IRetailerConnectorRegistry, SimulatedRetailerConnectorRegistry>();
        services.AddScoped<IRetailerConnectionStore, RetailerConnectionStore>();

        return services;
    }

    /// <summary>
    /// Registers Identity core, the EF stores, the claims factory and the application
    /// stores. The API project adds the sign-in manager and the cookie options,
    /// because those types come from the ASP.NET Core shared framework.
    /// </summary>
    public static IdentityBuilder AddIdentityAndStores(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        var identity = services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<RetailLoyaltyDbContext>()
            .AddClaimsPrincipalFactory<ApplicationUserClaimsPrincipalFactory>();

        services.AddScoped<ICustomerProfileReader, CustomerProfileStore>();
        services.AddScoped<ICustomerProfileWriter, CustomerProfileStore>();
        services.AddScoped<IRetailerWorkspaceReader, RetailerWorkspaceStore>();
        services.AddScoped<IAuditWriter, AuditWriter>();

        return identity;
    }
}

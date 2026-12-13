using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RetailLoyalty.Domain.Audit;
using RetailLoyalty.Domain.Catalogue;
using RetailLoyalty.Domain.Connectors;
using RetailLoyalty.Domain.Customers;
using RetailLoyalty.Domain.Insights;
using RetailLoyalty.Domain.Promotions;
using RetailLoyalty.Domain.Purchases;
using RetailLoyalty.Domain.Retailers;
using RetailLoyalty.Infrastructure.Persistence.Identity;

namespace RetailLoyalty.Infrastructure.Persistence;

/// <summary>
/// Application database context. Feature slices add their own entity
/// configurations under <c>Persistence/Configurations</c>.
/// </summary>
public sealed class RetailLoyaltyDbContext(DbContextOptions<RetailLoyaltyDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();

    public DbSet<Retailer> Retailers => Set<Retailer>();

    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    public DbSet<RetailerConnection> RetailerConnections => Set<RetailerConnection>();

    public DbSet<ConnectorRun> ConnectorRuns => Set<ConnectorRun>();

    public DbSet<Store> Stores => Set<Store>();

    public DbSet<CanonicalProduct> CanonicalProducts => Set<CanonicalProduct>();

    public DbSet<RetailerListing> RetailerListings => Set<RetailerListing>();

    public DbSet<Purchase> Purchases => Set<Purchase>();

    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();

    public DbSet<ImportBatch> ImportBatches => Set<ImportBatch>();

    public DbSet<ImportBatchIssue> ImportBatchIssues => Set<ImportBatchIssue>();

    public DbSet<InsightDismissal> InsightDismissals => Set<InsightDismissal>();

    public DbSet<Promotion> Promotions => Set<Promotion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RetailLoyaltyDbContext).Assembly);
    }
}

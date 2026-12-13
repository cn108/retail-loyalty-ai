using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailLoyalty.Domain.Customers;
using RetailLoyalty.Domain.Identity;
using RetailLoyalty.Domain.Retailers;
using RetailLoyalty.Infrastructure.Persistence.Identity;

namespace RetailLoyalty.Infrastructure.Persistence.Seed;

/// <summary>
/// Creates the deterministic demo dataset for identity. Safe to run more than once.
/// Runs only when <c>Demo:SeedOnStartup</c> is true in a Development or Demo
/// environment.
/// </summary>
public static class DemoDataSeeder
{
    /// <summary>Password for every demo account. Documentation only, never a real credential.</summary>
    public const string DemoPassword = "Demo!Passw0rd";

    public static readonly Guid NorthgateRetailerId = new("11111111-1111-4111-8111-111111111111");
    public static readonly Guid LarkspurRetailerId = new("22222222-2222-4222-8222-222222222222");
    public static readonly Guid FernwayRetailerId = new("33333333-3333-4333-8333-333333333333");

    public const string CustomerAEmail = "customer.a@demo.local";
    public const string CustomerBEmail = "customer.b@demo.local";
    public const string NorthgateAdminEmail = "admin.northgate@demo.local";
    public const string LarkspurAdminEmail = "admin.larkspur@demo.local";
    public const string PlatformAdminEmail = "platform.admin@demo.local";

    /// <summary>Fixed store ids, so purchase history can point at a known demo store.</summary>
    public static readonly Guid NorthgateHighStreetStoreId = new("44444444-4444-4444-8444-000000000001");

    public static readonly Guid LarkspurVillageStoreId = new("44444444-4444-4444-8444-000000000004");

    public static readonly Guid FernwayCentralStoreId = new("44444444-4444-4444-8444-000000000007");

    private static readonly (Guid Id, Guid RetailerId, string Name, string Town)[] StoreSeeds =
    [
        (new Guid("44444444-4444-4444-8444-000000000001"), NorthgateRetailerId, "Northgate High Street", "Manchester"),
        (new Guid("44444444-4444-4444-8444-000000000002"), NorthgateRetailerId, "Northgate Riverside", "Leeds"),
        (new Guid("44444444-4444-4444-8444-000000000003"), NorthgateRetailerId, "Northgate Station Road", "York"),
        (new Guid("44444444-4444-4444-8444-000000000004"), LarkspurRetailerId, "Larkspur Village", "Bath"),
        (new Guid("44444444-4444-4444-8444-000000000005"), LarkspurRetailerId, "Larkspur Market Square", "Bristol"),
        (new Guid("44444444-4444-4444-8444-000000000006"), LarkspurRetailerId, "Larkspur Hilltop", "Frome"),
        (new Guid("44444444-4444-4444-8444-000000000007"), FernwayRetailerId, "Fernway Central", "Reading"),
        (new Guid("44444444-4444-4444-8444-000000000008"), FernwayRetailerId, "Fernway Parade", "Slough"),
        (new Guid("44444444-4444-4444-8444-000000000009"), FernwayRetailerId, "Fernway Retail Park", "Bracknell"),
    ];

    public static int SeededStoreCount => StoreSeeds.Length;

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(services);

        var db = services.GetRequiredService<RetailLoyaltyDbContext>();
        await db.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);

        var now = DateTimeOffset.UtcNow;
        await EnsureRetailersAsync(db, now, cancellationToken).ConfigureAwait(false);
        await EnsureStoresAsync(db, now, cancellationToken).ConfigureAwait(false);
        await EnsureRolesAsync(services).ConfigureAwait(false);

        var users = services.GetRequiredService<UserManager<ApplicationUser>>();

        var customerA = await EnsureUserAsync(
            users, CustomerAEmail, "Alex Morgan", DemoRoles.Customer, null, cancellationToken).ConfigureAwait(false);

        var customerB = await EnsureUserAsync(
            users, CustomerBEmail, "Blair Okafor", DemoRoles.Customer, null, cancellationToken).ConfigureAwait(false);

        await EnsureUserAsync(
            users, NorthgateAdminEmail, "Northgate Store Team", DemoRoles.RetailerAdmin,
            NorthgateRetailerId, cancellationToken).ConfigureAwait(false);

        await EnsureUserAsync(
            users, LarkspurAdminEmail, "Larkspur Store Team", DemoRoles.RetailerAdmin,
            LarkspurRetailerId, cancellationToken).ConfigureAwait(false);

        await EnsureUserAsync(
            users, PlatformAdminEmail, "Platform Operator", DemoRoles.PlatformAdmin,
            null, cancellationToken).ConfigureAwait(false);

        await EnsureProfileAsync(db, customerA.Id, "Alex Morgan", now, cancellationToken).ConfigureAwait(false);
        await EnsureProfileAsync(db, customerB.Id, "Blair Okafor", now, cancellationToken).ConfigureAwait(false);
    }

    private static async Task EnsureRetailersAsync(
        RetailLoyaltyDbContext db,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        (Guid Id, string Name)[] retailers =
        [
            (NorthgateRetailerId, "Northgate Market"),
            (LarkspurRetailerId, "Larkspur Local"),
            (FernwayRetailerId, "Fernway Pharmacy & Home"),
        ];

        foreach (var (id, name) in retailers)
        {
            var exists = await db.Retailers
                .AnyAsync(retailer => retailer.Id == id, cancellationToken)
                .ConfigureAwait(false);

            if (!exists)
            {
                db.Retailers.Add(Retailer.CreateSimulated(id, name, now));
            }
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task EnsureStoresAsync(
        RetailLoyaltyDbContext db,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        foreach (var (id, retailerId, name, town) in StoreSeeds)
        {
            var exists = await db.Stores
                .AnyAsync(store => store.Id == id, cancellationToken)
                .ConfigureAwait(false);

            if (!exists)
            {
                db.Stores.Add(Store.CreateSimulated(id, retailerId, name, town, now));
            }
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task EnsureRolesAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        foreach (var role in DemoRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role).ConfigureAwait(false))
            {
                var result = await roleManager.CreateAsync(new IdentityRole<Guid>(role)).ConfigureAwait(false);
                EnsureSucceeded(result, $"create role {role}");
            }
        }
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> users,
        string email,
        string displayName,
        string role,
        Guid? retailerId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await users.FindByEmailAsync(email).ConfigureAwait(false);

        if (user is null)
        {
            user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DisplayName = displayName,
                RetailerId = retailerId,
            };

            EnsureSucceeded(await users.CreateAsync(user, DemoPassword).ConfigureAwait(false), $"create account {email}");
        }
        else if (user.DisplayName != displayName || user.RetailerId != retailerId)
        {
            // Update only when a value changed: a blind update on every start makes two
            // starting instances race on the Identity concurrency stamp.
            user.DisplayName = displayName;
            user.RetailerId = retailerId;
            EnsureSucceeded(await users.UpdateAsync(user).ConfigureAwait(false), $"update account {email}");
        }

        if (!await users.IsInRoleAsync(user, role).ConfigureAwait(false))
        {
            EnsureSucceeded(await users.AddToRoleAsync(user, role).ConfigureAwait(false), $"add {email} to {role}");
        }

        return user;
    }

    private static async Task EnsureProfileAsync(
        RetailLoyaltyDbContext db,
        Guid userId,
        string displayName,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var exists = await db.CustomerProfiles
            .AnyAsync(profile => profile.UserId == userId, cancellationToken)
            .ConfigureAwait(false);

        if (exists)
        {
            return;
        }

        db.CustomerProfiles.Add(CustomerProfile.Create(userId, displayName, now));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static void EnsureSucceeded(IdentityResult result, string operation)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join("; ", result.Errors.Select(error => $"{error.Code}: {error.Description}"));
        throw new InvalidOperationException($"Demo seed could not {operation}. {errors}");
    }
}

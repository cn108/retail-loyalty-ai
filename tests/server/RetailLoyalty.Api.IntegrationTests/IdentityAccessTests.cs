using System.Net;
using System.Net.Http.Json;
using RetailLoyalty.Infrastructure.Persistence.Seed;
using static RetailLoyalty.Api.IntegrationTests.AuthTestClient;

namespace RetailLoyalty.Api.IntegrationTests;

/// <summary>
/// Security acceptance tests for slice 2 (G2). Every refusal case is a required
/// test, not an optional extra.
/// </summary>
public sealed class IdentityAccessTests(AuthApiFactory factory) : IClassFixture<AuthApiFactory>
{
    [Fact]
    public async Task Unauthenticated_user_cannot_read_own_profile_endpoint()
    {
        await factory.EnsureDatabaseAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Sign_in_with_valid_demo_account_returns_roles()
    {
        await factory.EnsureDatabaseAsync();

        using var client = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        var me = await client.GetFromJsonAsync<MeDto>("/api/v1/me");

        Assert.NotNull(me);
        Assert.Equal(DemoDataSeeder.CustomerAEmail, me.Email);
        Assert.Contains("Customer", me.Roles);
        Assert.Null(me.RetailerId);
    }

    [Fact]
    public async Task Wrong_password_returns_generic_401()
    {
        await factory.EnsureDatabaseAsync();
        using var client = factory.CreateClient();

        var response = await PostJsonAsync(
            client,
            "/api/v1/auth/login",
            new { email = DemoDataSeeder.CustomerAEmail, password = "Wrong!Password1" });

        AssertProblem(response, HttpStatusCode.Unauthorized);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("does not exist", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("password is incorrect", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Login_without_antiforgery_token_is_rejected()
    {
        await factory.EnsureDatabaseAsync();
        using var client = factory.CreateClient();

        var response = await PostJsonAsync(
            client,
            "/api/v1/auth/login",
            new { email = DemoDataSeeder.CustomerAEmail, password = DemoDataSeeder.DemoPassword },
            withCsrfToken: false);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Customer_can_read_own_profile_but_not_another_customer_profile()
    {
        await factory.EnsureDatabaseAsync();

        using var customerB = await SignInAsync(factory, DemoDataSeeder.CustomerBEmail);
        var customerBId = await GetUserIdAsync(customerB);

        using var customerA = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        var ownId = await GetUserIdAsync(customerA);

        var own = await customerA.GetAsync($"/api/v1/customers/{ownId}");
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);

        var substituted = await customerA.GetAsync($"/api/v1/customers/{customerBId}");
        AssertProblem(substituted, HttpStatusCode.Forbidden);

        var ownProfile = await own.Content.ReadFromJsonAsync<ProfileDto>();
        Assert.NotNull(ownProfile);
        Assert.Equal(ownId, ownProfile.UserId);
        Assert.DoesNotContain("Blair", ownProfile.DisplayName, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Customer_cannot_call_retailer_admin_endpoint()
    {
        await factory.EnsureDatabaseAsync();
        using var client = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);

        var response = await client.GetAsync($"/api/v1/admin/retailer/{DemoDataSeeder.NorthgateRetailerId}/workspace");

        AssertProblem(response, HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Retailer_admin_reaches_own_tenant_only()
    {
        await factory.EnsureDatabaseAsync();
        using var client = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);

        var own = await client.GetAsync($"/api/v1/admin/retailer/{DemoDataSeeder.NorthgateRetailerId}/workspace");
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);

        var workspace = await own.Content.ReadFromJsonAsync<WorkspaceDto>();
        Assert.NotNull(workspace);
        Assert.Equal("Northgate Market", workspace.RetailerName);
        Assert.True(workspace.Simulated);

        var otherTenant = await client.GetAsync($"/api/v1/admin/retailer/{DemoDataSeeder.LarkspurRetailerId}/workspace");
        AssertProblem(otherTenant, HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Platform_status_requires_the_platform_admin_role()
    {
        await factory.EnsureDatabaseAsync();

        using var customer = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);
        var customerAttempt = await customer.GetAsync("/api/v1/platform/status");
        AssertProblem(customerAttempt, HttpStatusCode.Forbidden);

        using var retailerAdmin = await SignInAsync(factory, DemoDataSeeder.NorthgateAdminEmail);
        var adminAttempt = await retailerAdmin.GetAsync("/api/v1/platform/status");
        AssertProblem(adminAttempt, HttpStatusCode.Forbidden);

        using var platformAdmin = await SignInAsync(factory, DemoDataSeeder.PlatformAdminEmail);
        var response = await platformAdmin.GetAsync("/api/v1/platform/status");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var status = await response.Content.ReadFromJsonAsync<PlatformStatusDto>();
        Assert.NotNull(status);
        Assert.Equal("simulated-demo", status.DataMode);
        Assert.True(status.Retailers >= 3);
    }

    [Fact]
    public async Task Sign_out_ends_the_session()
    {
        await factory.EnsureDatabaseAsync();
        using var client = await SignInAsync(factory, DemoDataSeeder.CustomerAEmail);

        var before = await client.GetAsync("/api/v1/me");
        Assert.Equal(HttpStatusCode.OK, before.StatusCode);

        var signOut = await PostJsonAsync(client, "/api/v1/auth/logout", new { });
        Assert.Equal(HttpStatusCode.NoContent, signOut.StatusCode);

        var after = await client.GetAsync("/api/v1/me");
        Assert.Equal(HttpStatusCode.Unauthorized, after.StatusCode);
    }

    [Fact]
    public async Task Admin_routes_reject_a_customer_even_with_a_retailer_id_in_the_route()
    {
        await factory.EnsureDatabaseAsync();
        using var client = await SignInAsync(factory, DemoDataSeeder.LarkspurAdminEmail);

        // A retailer admin from another tenant cannot reach Northgate.
        var response = await client.GetAsync($"/api/v1/admin/retailer/{DemoDataSeeder.NorthgateRetailerId}/workspace");

        AssertProblem(response, HttpStatusCode.Forbidden);
    }
}

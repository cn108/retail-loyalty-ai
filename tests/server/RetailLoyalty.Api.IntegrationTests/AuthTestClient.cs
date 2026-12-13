using System.Net.Http.Json;
using Microsoft.Net.Http.Headers;
using RetailLoyalty.Infrastructure.Persistence.Seed;

namespace RetailLoyalty.Api.IntegrationTests;

internal sealed record CsrfTokenResponse(string Token);

/// <summary>
/// Drives the real browser flow: fetch an anti-forgery token, post credentials with
/// the token header, and keep the session cookie for later calls.
/// </summary>
internal static class AuthTestClient
{
    public const string CsrfHeaderName = "X-CSRF-TOKEN";

    public static async Task<string> GetCsrfTokenAsync(HttpClient client)
    {
        var response = await client.GetAsync("/api/v1/auth/csrf");
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<CsrfTokenResponse>();
        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload.Token));

        return payload.Token;
    }

    public static async Task<HttpResponseMessage> PostJsonAsync(
        HttpClient client,
        string path,
        object body,
        bool withCsrfToken = true)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(body),
        };

        if (withCsrfToken)
        {
            request.Headers.Add(CsrfHeaderName, await GetCsrfTokenAsync(client));
        }

        return await client.SendAsync(request);
    }

    public static async Task<HttpClient> SignInAsync(
        AuthApiFactory factory,
        string email,
        string password = DemoDataSeeder.DemoPassword)
    {
        var client = factory.CreateClient();
        var response = await PostJsonAsync(client, "/api/v1/auth/login", new { email, password });
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);

        return client;
    }

    public static async Task<Guid> GetUserIdAsync(HttpClient signedInClient)
    {
        var me = await signedInClient.GetFromJsonAsync<MeDto>("/api/v1/me");
        Assert.NotNull(me);
        return me.UserId;
    }

    internal sealed record MeDto(Guid UserId, string Email, string DisplayName, string[] Roles, Guid? RetailerId, string? RetailerName);

    internal sealed record WorkspaceDto(Guid RetailerId, string RetailerName, bool Simulated);

    internal sealed record ProfileDto(Guid UserId, string DisplayName);

    internal sealed record PlatformStatusDto(string Environment, string DataMode, int Retailers);

    internal static void AssertProblem(HttpResponseMessage response, System.Net.HttpStatusCode expectedStatus)
    {
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.True(response.Headers.Contains("X-Correlation-ID"));
    }

    internal static string? GetSetCookie(HttpResponseMessage response) =>
        response.Headers.TryGetValues(HeaderNames.SetCookie, out var values) ? string.Join(";", values) : null;
}

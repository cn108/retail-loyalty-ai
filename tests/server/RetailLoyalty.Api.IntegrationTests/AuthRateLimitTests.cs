using System.Net;

namespace RetailLoyalty.Api.IntegrationTests;

/// <summary>
/// G2 requires the auth rate limit to be exercised by a test, not only configured.
/// The group allows the configured number of requests in its window, then refuses
/// with 429, while health endpoints stay outside the limit (KI-10, T2.8).
/// </summary>
public sealed class AuthRateLimitTests(RateLimitApiFactory factory)
    : IClassFixture<RateLimitApiFactory>
{
    [Fact]
    public async Task Auth_group_allows_the_limit_then_rejects_with_429()
    {
        using var client = factory.CreateClient();

        for (var attempt = 1; attempt <= RateLimitApiFactory.PermitLimit; attempt++)
        {
            var allowed = await client.GetAsync("/api/v1/auth/csrf");
            Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        }

        var refused = await client.GetAsync("/api/v1/auth/csrf");

        Assert.Equal(HttpStatusCode.TooManyRequests, refused.StatusCode);
        Assert.True(refused.Headers.Contains("X-Correlation-ID"));

        // Health checks are not in the limited group, so they still answer.
        var health = await client.GetAsync("/health/live");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
    }
}

namespace RetailLoyalty.Application.Abstractions;

/// <summary>
/// The authenticated caller, resolved from the server-side authentication ticket.
/// No value here is taken from a request body, route or query string.
/// </summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    Guid? UserId { get; }

    /// <summary>Retailer tenant id for retailer staff, otherwise null.</summary>
    Guid? RetailerId { get; }

    string? DisplayName { get; }

    string? Email { get; }

    bool IsInRole(string role);
}

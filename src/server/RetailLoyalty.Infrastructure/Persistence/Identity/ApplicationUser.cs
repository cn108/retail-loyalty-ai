using Microsoft.AspNetCore.Identity;

namespace RetailLoyalty.Infrastructure.Persistence.Identity;

/// <summary>
/// Authentication identity. Retailer staff carry a tenant id, which is copied into
/// a claim at sign-in and is never taken from a request.
/// </summary>
public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Retailer tenant for retailer staff; null for customers and platform staff.</summary>
    public Guid? RetailerId { get; set; }
}

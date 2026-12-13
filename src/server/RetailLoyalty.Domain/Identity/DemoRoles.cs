namespace RetailLoyalty.Domain.Identity;

/// <summary>
/// Role and claim vocabulary for the demonstration product. Roles alone never
/// grant access to a resource: the retailer tenant claim and the authenticated
/// user id are checked too.
/// </summary>
public static class DemoRoles
{
    public const string Customer = "Customer";
    public const string RetailerAdmin = "RetailerAdmin";
    public const string PlatformAdmin = "PlatformAdmin";
    public const string SupportReadOnly = "SupportReadOnly";

    /// <summary>Claim that carries the retailer tenant id for retailer staff.</summary>
    public const string RetailerClaimType = "retailer_id";

    /// <summary>Claim that carries the display name of the signed-in user.</summary>
    public const string DisplayNameClaimType = "display_name";

    public static readonly IReadOnlyList<string> All =
    [
        Customer,
        RetailerAdmin,
        PlatformAdmin,
        SupportReadOnly,
    ];
}

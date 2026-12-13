namespace RetailLoyalty.Domain.Customers;

/// <summary>
/// Customer-facing profile. The key is the identity user id, so a profile cannot
/// exist without an authenticated owner and cannot be re-pointed at another user.
/// </summary>
public sealed class CustomerProfile
{
    public const int DisplayNameMaxLength = 120;

    private CustomerProfile()
    {
    }

    public Guid UserId { get; private set; }

    public string DisplayName { get; private set; } = string.Empty;

    public string Locale { get; private set; } = "en-GB";

    public string TimeZone { get; private set; } = "Europe/London";

    public DateTimeOffset CreatedAt { get; private set; }

    public static CustomerProfile Create(Guid userId, string displayName, DateTimeOffset now)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A customer profile needs a user id.", nameof(userId));
        }

        var profile = new CustomerProfile
        {
            UserId = userId,
            CreatedAt = now,
        };

        profile.Rename(displayName);
        return profile;
    }

    public void Rename(string displayName)
    {
        var trimmed = (displayName ?? string.Empty).Trim();
        if (trimmed.Length is 0 or > DisplayNameMaxLength)
        {
            throw new ArgumentException(
                $"Display name must be between 1 and {DisplayNameMaxLength} characters.",
                nameof(displayName));
        }

        DisplayName = trimmed;
    }
}

namespace RetailLoyalty.Domain.Connectors;

/// <summary>
/// Identity of one retailer connector. A connector is simulated in this product:
/// no retailer account, credential or live system is behind it.
/// </summary>
public sealed record RetailerConnectorDescriptor
{
    private RetailerConnectorDescriptor()
    {
    }

    public string Key { get; private init; } = string.Empty;

    public Guid RetailerId { get; private init; }

    public string DisplayName { get; private init; } = string.Empty;

    public ConnectorCapability Capabilities { get; private init; }

    public bool IsSimulated { get; private init; }

    public static RetailerConnectorDescriptor CreateSimulated(
        string key,
        Guid retailerId,
        string displayName,
        ConnectorCapability capabilities)
    {
        var trimmedKey = (key ?? string.Empty).Trim();
        if (!IsValidKey(trimmedKey))
        {
            throw new ArgumentException(
                "A connector key must be 3 to 60 lower-case letters, digits or hyphens.",
                nameof(key));
        }

        if (retailerId == Guid.Empty)
        {
            throw new ArgumentException("A connector needs a retailer id.", nameof(retailerId));
        }

        var trimmedName = (displayName ?? string.Empty).Trim();
        if (trimmedName.Length is 0 or > 120)
        {
            throw new ArgumentException(
                "A connector display name must be between 1 and 120 characters.",
                nameof(displayName));
        }

        if (!capabilities.HasFlag(ConnectorCapability.Catalogue))
        {
            throw new ArgumentException(
                "Every demo connector must supply a catalogue.",
                nameof(capabilities));
        }

        return new RetailerConnectorDescriptor
        {
            Key = trimmedKey,
            RetailerId = retailerId,
            DisplayName = trimmedName,
            Capabilities = capabilities,
            IsSimulated = true,
        };
    }

    /// <summary>A key is 3 to 60 lower-case letters, digits or hyphens.</summary>
    public static bool IsValidKey(string? key)
    {
        var trimmed = (key ?? string.Empty).Trim();
        if (trimmed.Length is < 3 or > 60)
        {
            return false;
        }

        foreach (var character in trimmed)
        {
            if (!char.IsAsciiLetterLower(character) && !char.IsAsciiDigit(character) && character != '-')
            {
                return false;
            }
        }

        return true;
    }
}

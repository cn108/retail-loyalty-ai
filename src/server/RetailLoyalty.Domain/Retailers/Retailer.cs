namespace RetailLoyalty.Domain.Retailers;

/// <summary>
/// A retailer organisation. In the demo every retailer is simulated: no real
/// account, contract or system is connected.
/// </summary>
public sealed class Retailer
{
    private Retailer()
    {
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public bool IsSimulated { get; private set; } = true;

    public DateTimeOffset CreatedAt { get; private set; }

    public static Retailer CreateSimulated(Guid id, string name, DateTimeOffset now)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("A retailer needs an id.", nameof(id));
        }

        var trimmed = (name ?? string.Empty).Trim();
        if (trimmed.Length is 0 or > 120)
        {
            throw new ArgumentException("Retailer name must be between 1 and 120 characters.", nameof(name));
        }

        return new Retailer
        {
            Id = id,
            Name = trimmed,
            IsSimulated = true,
            CreatedAt = now,
        };
    }
}

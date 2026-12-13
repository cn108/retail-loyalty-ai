namespace RetailLoyalty.Domain.Retailers;

/// <summary>
/// A simulated shop belonging to one retailer. No real store address or trading
/// location is represented.
/// </summary>
public sealed class Store
{
    private Store()
    {
    }

    public Guid Id { get; private set; }

    public Guid RetailerId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Town { get; private set; } = string.Empty;

    public bool IsSimulated { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public static Store CreateSimulated(
        Guid id,
        Guid retailerId,
        string name,
        string town,
        DateTimeOffset now)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("A store needs an id.", nameof(id));
        }

        if (retailerId == Guid.Empty)
        {
            throw new ArgumentException("A store needs a retailer id.", nameof(retailerId));
        }

        var trimmedName = (name ?? string.Empty).Trim();
        if (trimmedName.Length is 0 or > 120)
        {
            throw new ArgumentException("A store name must be between 1 and 120 characters.", nameof(name));
        }

        var trimmedTown = (town ?? string.Empty).Trim();
        if (trimmedTown.Length is 0 or > 80)
        {
            throw new ArgumentException("A store town must be between 1 and 80 characters.", nameof(town));
        }

        if (now == default)
        {
            throw new ArgumentException("A store needs a creation time.", nameof(now));
        }

        return new Store
        {
            Id = id,
            RetailerId = retailerId,
            Name = trimmedName,
            Town = trimmedTown,
            IsSimulated = true,
            CreatedAt = now,
        };
    }
}

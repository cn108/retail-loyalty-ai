namespace RetailLoyalty.Domain.Promotions;

/// <summary>
/// A simulated retailer promotion. It starts as a draft, can be scheduled, paused,
/// expired and archived, and it always belongs to exactly one retailer tenant.
/// Dates are checked here, so an ended promotion cannot become active again.
/// </summary>
public sealed class Promotion
{
    private const int MaximumProducts = 50;
    private readonly List<PromotionProduct> _products = [];

    private Promotion()
    {
    }

    public Guid Id { get; private set; }

    public Guid RetailerId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Terms { get; private set; } = string.Empty;

    public PromotionStatus Status { get; private set; }

    public DiscountType DiscountType { get; private set; }

    /// <summary>A percentage from 0.01 to 100, or a fixed amount in <see cref="Currency"/>.</summary>
    public decimal DiscountValue { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public DateTimeOffset StartsAt { get; private set; }

    public DateTimeOffset EndsAt { get; private set; }

    public int MinimumQuantity { get; private set; }

    /// <summary>Simulated member-only offer. A demo customer is a simulated member.</summary>
    public bool MemberOnly { get; private set; }

    /// <summary>True when the promotion may combine with another one.</summary>
    public bool Stackable { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public IReadOnlyList<PromotionProduct> Products => _products;

    public static Promotion Create(
        Guid retailerId,
        string title,
        string terms,
        DiscountType discountType,
        decimal discountValue,
        string currency,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt,
        int minimumQuantity,
        bool memberOnly,
        bool stackable,
        IEnumerable<Guid> productIds,
        DateTimeOffset now)
    {
        if (retailerId == Guid.Empty)
        {
            throw new ArgumentException("A promotion needs a retailer id.", nameof(retailerId));
        }

        if (now == default)
        {
            throw new ArgumentException("A promotion needs the time it was created.", nameof(now));
        }

        var promotion = new Promotion
        {
            Id = Guid.NewGuid(),
            RetailerId = retailerId,
            CreatedAt = now,
            UpdatedAt = now,
            Status = PromotionStatus.Draft,
        };

        promotion.ApplyDetails(
            title,
            terms,
            discountType,
            discountValue,
            currency,
            startsAt,
            endsAt,
            minimumQuantity,
            memberOnly,
            stackable,
            productIds);

        return promotion;
    }

    /// <summary>Changes the offer. An expired or archived promotion cannot be edited.</summary>
    public void UpdateDetails(
        string title,
        string terms,
        DiscountType discountType,
        decimal discountValue,
        string currency,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt,
        int minimumQuantity,
        bool memberOnly,
        bool stackable,
        IEnumerable<Guid> productIds,
        DateTimeOffset now)
    {
        if (Status is PromotionStatus.Expired or PromotionStatus.Archived)
        {
            throw new InvalidPromotionStateException("An ended promotion cannot be edited.");
        }

        ApplyDetails(
            title,
            terms,
            discountType,
            discountValue,
            currency,
            startsAt,
            endsAt,
            minimumQuantity,
            memberOnly,
            stackable,
            productIds);

        UpdatedAt = now;
    }

    /// <summary>Makes the offer live now, or scheduled when its start is in the future.</summary>
    public void Activate(DateTimeOffset now)
    {
        if (Status is PromotionStatus.Expired or PromotionStatus.Archived)
        {
            throw new InvalidPromotionStateException("An ended promotion cannot be activated.");
        }

        if (now >= EndsAt)
        {
            throw new InvalidPromotionStateException("A promotion that has ended cannot be activated.");
        }

        Status = now < StartsAt ? PromotionStatus.Scheduled : PromotionStatus.Active;
        UpdatedAt = now;
    }

    public void Pause(DateTimeOffset now)
    {
        if (Status is not (PromotionStatus.Active or PromotionStatus.Scheduled))
        {
            throw new InvalidPromotionStateException("Only an active or scheduled promotion can be paused.");
        }

        Status = PromotionStatus.Paused;
        UpdatedAt = now;
    }

    public void Expire(DateTimeOffset now)
    {
        if (Status is PromotionStatus.Archived)
        {
            throw new InvalidPromotionStateException("An archived promotion cannot expire again.");
        }

        Status = PromotionStatus.Expired;
        UpdatedAt = now;
    }

    public void Archive(DateTimeOffset now)
    {
        if (Status is not (PromotionStatus.Expired or PromotionStatus.Draft))
        {
            throw new InvalidPromotionStateException("Only an expired or draft promotion can be archived.");
        }

        Status = PromotionStatus.Archived;
        UpdatedAt = now;
    }

    /// <summary>
    /// The state as of a moment. An active promotion before its start reads as
    /// scheduled, and any live promotion after its end reads as expired.
    /// </summary>
    public PromotionStatus StatusAt(DateTimeOffset now)
    {
        if (Status is PromotionStatus.Active or PromotionStatus.Scheduled or PromotionStatus.Paused
            && now >= EndsAt)
        {
            return PromotionStatus.Expired;
        }

        if (Status is PromotionStatus.Scheduled && now >= StartsAt)
        {
            return PromotionStatus.Active;
        }

        if (Status is PromotionStatus.Active && now < StartsAt)
        {
            return PromotionStatus.Scheduled;
        }

        return Status;
    }

    public bool Covers(Guid canonicalProductId) =>
        _products.Any(product => product.CanonicalProductId == canonicalProductId);

    private void ApplyDetails(
        string title,
        string terms,
        DiscountType discountType,
        decimal discountValue,
        string currency,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt,
        int minimumQuantity,
        bool memberOnly,
        bool stackable,
        IEnumerable<Guid> productIds)
    {
        var trimmedTitle = Required(title, 120, "title");
        var trimmedTerms = Required(terms, 400, "terms");

        if (startsAt == default)
        {
            throw new ArgumentException("A promotion needs a start time.", nameof(startsAt));
        }

        if (endsAt <= startsAt)
        {
            throw new ArgumentException("A promotion must end after it starts.", nameof(endsAt));
        }

        if (minimumQuantity is < 1 or > 99)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minimumQuantity),
                "A minimum quantity is between 1 and 99.");
        }

        if (currency is null || currency.Length != 3 || !currency.All(char.IsAsciiLetterUpper))
        {
            throw new ArgumentException("A currency must be a three-letter upper-case ISO 4217 code.", nameof(currency));
        }

        if (decimal.Round(discountValue, 2) != discountValue || discountValue <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(discountValue),
                "A discount must be more than zero and use at most two decimal places.");
        }

        if (discountType == DiscountType.Percentage && discountValue > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(discountValue),
                "A percentage discount cannot exceed 100.");
        }

        ArgumentNullException.ThrowIfNull(productIds);
        var ids = productIds.Distinct().ToArray();

        if (ids.Length == 0 || ids.Length > MaximumProducts)
        {
            throw new ArgumentException(
                $"A promotion covers between 1 and {MaximumProducts} products.",
                nameof(productIds));
        }

        if (ids.Any(id => id == Guid.Empty))
        {
            throw new ArgumentException("A promotion product id cannot be empty.", nameof(productIds));
        }

        Title = trimmedTitle;
        Terms = trimmedTerms;
        DiscountType = discountType;
        DiscountValue = discountValue;
        Currency = currency;
        StartsAt = startsAt;
        EndsAt = endsAt;
        MinimumQuantity = minimumQuantity;
        MemberOnly = memberOnly;
        Stackable = stackable;

        // Keep the links that stay, add the new ones and drop the rest. Rebuilding
        // every link would insert a row before deleting the old one and hit the
        // unique index on (promotion, product).
        var covered = ids.ToHashSet();

        foreach (var product in _products
                     .Where(link => !covered.Contains(link.CanonicalProductId))
                     .ToArray())
        {
            _products.Remove(product);
        }

        var linked = _products.Select(link => link.CanonicalProductId).ToHashSet();

        foreach (var id in ids.Where(id => !linked.Contains(id)))
        {
            _products.Add(PromotionProduct.Create(Id, id));
        }
    }

    private static string Required(string? value, int maxLength, string field)
    {
        var trimmed = (value ?? string.Empty).Trim();
        if (trimmed.Length is 0 || trimmed.Length > maxLength)
        {
            throw new ArgumentException(
                $"A {field} must be between 1 and {maxLength} characters.",
                field);
        }

        return trimmed;
    }
}

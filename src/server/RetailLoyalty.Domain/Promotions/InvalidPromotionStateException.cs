namespace RetailLoyalty.Domain.Promotions;

/// <summary>An action the promotion's current state does not allow.</summary>
public sealed class InvalidPromotionStateException(string message) : Exception(message);

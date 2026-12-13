namespace RetailLoyalty.Domain.Catalogue;

/// <summary>Review state of a listing match. Nothing is merged without review.</summary>
public enum MatchState
{
    Matched,
    NeedsReview,
}

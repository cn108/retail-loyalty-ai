namespace RetailLoyalty.Domain.Purchases;

/// <summary>Outcome of one import batch.</summary>
public enum ImportBatchStatus
{
    /// <summary>Every row was accepted.</summary>
    Succeeded,

    /// <summary>Some rows were accepted and some rejected.</summary>
    Partial,

    /// <summary>No row was accepted.</summary>
    Failed,
}

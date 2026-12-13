namespace RetailLoyalty.Domain.Purchases;

/// <summary>
/// One import attempt for one customer. The idempotency key makes a repeat request
/// find this batch instead of importing again. Counts are stored so the UI can
/// report exactly what happened, including rejected rows.
/// </summary>
public sealed class ImportBatch
{
    private readonly List<ImportBatchIssue> _issues = [];

    private ImportBatch()
    {
    }

    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    public string SourceLabel { get; private set; } = string.Empty;

    public string IdempotencyKey { get; private set; } = string.Empty;

    public ImportBatchStatus Status { get; private set; }

    public int RowsAccepted { get; private set; }

    public int RowsRejected { get; private set; }

    public int PurchasesImported { get; private set; }

    public int PurchasesSkipped { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset FinishedAt { get; private set; }

    public IReadOnlyList<ImportBatchIssue> Issues => _issues;

    public static ImportBatch Create(Guid customerId, string sourceLabel, string idempotencyKey, DateTimeOffset now)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("An import batch needs a customer id.", nameof(customerId));
        }

        var source = (sourceLabel ?? string.Empty).Trim();
        if (source.Length is 0 or > 120)
        {
            throw new ArgumentException("An import batch needs a source label.", nameof(sourceLabel));
        }

        var key = (idempotencyKey ?? string.Empty).Trim();
        if (key.Length is 0 or > 100)
        {
            throw new ArgumentException(
                "An import batch needs an idempotency key of 1 to 100 characters.",
                nameof(idempotencyKey));
        }

        if (now == default)
        {
            throw new ArgumentException("An import batch needs a start time.", nameof(now));
        }

        return new ImportBatch
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            SourceLabel = source,
            IdempotencyKey = key,
            Status = ImportBatchStatus.Succeeded,
            StartedAt = now,
        };
    }

    public void Complete(
        int purchasesImported,
        int purchasesSkipped,
        IReadOnlyList<(int LineNumber, string Reason)> issues,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(issues);

        if (purchasesImported < 0 || purchasesSkipped < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(purchasesImported), "Import counts cannot be negative.");
        }

        PurchasesImported = purchasesImported;
        PurchasesSkipped = purchasesSkipped;
        RowsRejected = issues.Count;
        RowsAccepted = purchasesImported + purchasesSkipped;

        foreach (var (lineNumber, reason) in issues)
        {
            _issues.Add(ImportBatchIssue.Create(Id, lineNumber, reason));
        }

        Status = RowsRejected == 0
            ? ImportBatchStatus.Succeeded
            : RowsAccepted > 0 ? ImportBatchStatus.Partial : ImportBatchStatus.Failed;

        FinishedAt = now;
    }
}

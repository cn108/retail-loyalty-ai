namespace RetailLoyalty.Domain.Purchases;

/// <summary>One rejected row, kept so the import report says what failed and why.</summary>
public sealed class ImportBatchIssue
{
    private ImportBatchIssue()
    {
    }

    public Guid Id { get; private set; }

    public Guid ImportBatchId { get; private set; }

    /// <summary>Position of the row in the submitted batch, starting at 1.</summary>
    public int LineNumber { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    internal static ImportBatchIssue Create(Guid importBatchId, int lineNumber, string reason)
    {
        var trimmed = (reason ?? string.Empty).Trim();

        if (lineNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(lineNumber), "A line number starts at 1.");
        }

        if (trimmed.Length is 0 or > 300)
        {
            throw new ArgumentException("An issue needs a reason of 1 to 300 characters.", nameof(reason));
        }

        return new ImportBatchIssue
        {
            Id = Guid.NewGuid(),
            ImportBatchId = importBatchId,
            LineNumber = lineNumber,
            Reason = trimmed,
        };
    }
}

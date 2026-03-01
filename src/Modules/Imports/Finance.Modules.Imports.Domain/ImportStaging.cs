using Finance.Common.Domain;

namespace Finance.Modules.Imports.Domain;

public sealed class ImportStaging : Entity
{
    private ImportStaging() { }

    public ImportStaging(
        Guid id,
        Guid jobId,
        int rowIndex,
        DateTime occurredAtUtc,
        decimal amount,
        string? description,
        string? descriptionNormalized,
        Guid? categoryId,
        Guid? duplicateOfId,
        string? dedupHash,
        string? rawLineJson)
    {
        Id = id;
        JobId = jobId;
        RowIndex = rowIndex;
        OccurredAtUtc = occurredAtUtc;
        Amount = amount;
        Description = description ?? string.Empty;
        DescriptionNormalized = descriptionNormalized ?? string.Empty;
        CategoryId = categoryId;
        DuplicateOfId = duplicateOfId;
        DedupHash = dedupHash ?? string.Empty;
        RawLineJson = rawLineJson ?? string.Empty;
    }

    public Guid Id { get; private set; }
    public Guid JobId { get; private set; }
    public int RowIndex { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string DescriptionNormalized { get; private set; } = string.Empty;
    public Guid? CategoryId { get; private set; }
    public Guid? DuplicateOfId { get; private set; }
    public string DedupHash { get; private set; } = string.Empty;
    public string RawLineJson { get; private set; } = string.Empty;

    public bool IsDuplicate => DuplicateOfId.HasValue;
}

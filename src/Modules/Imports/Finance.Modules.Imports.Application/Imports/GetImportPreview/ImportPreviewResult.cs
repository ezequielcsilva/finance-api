namespace Finance.Modules.Imports.Application.Imports.GetImportPreview;

public sealed record ImportPreviewResult(
    Guid JobId,
    string OriginalFileHash,
    string SourceKey,
    IReadOnlyList<ImportPreviewItem> Drafts,
    int DuplicatesCount);

public sealed record ImportPreviewItem(
    Guid Id,
    int RowIndex,
    DateTime OccurredAtUtc,
    decimal Amount,
    string Description,
    bool IsDuplicate,
    string? RawLineJson);

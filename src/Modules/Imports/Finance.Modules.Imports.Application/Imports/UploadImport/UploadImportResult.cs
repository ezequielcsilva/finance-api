namespace Finance.Modules.Imports.Application.Imports.UploadImport;

public sealed record UploadImportResult(
    Guid JobId,
    string OriginalFileHash,
    int RowsCount,
    int DuplicatesCount);

namespace Finance.Modules.Ledgers.Application.Imports;

public sealed record ImportQueueItem(
    Guid TenantId,
    Guid AccountId,
    string FileName,
    string ContentType,
    byte[] Content,
    CsvColumnMapping? ColumnMapping = null,
    Guid? DefaultCategoryId = null);

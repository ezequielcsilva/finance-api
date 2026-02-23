namespace Finance.Modules.Ledgers.Application.Export.GetExportTransactions;

public sealed record ExportTransactionDto(
    Guid Id,
    DateTime OccurredAtUtc,
    string AccountName,
    string? AccountNumber,
    decimal Amount,
    string Description,
    string? CategoryName,
    string? CategoryGroup,
    string? CostCenterName,
    string? CostCenterCode,
    string? Tags);

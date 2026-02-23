using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Export.GetExportTransactions;

public sealed record GetExportTransactionsQuery(
    DateOnly From,
    DateOnly To,
    Guid? AccountId,
    Guid? LedgerId,
    string Format = "csv") : IQuery<IReadOnlyList<ExportTransactionDto>>;

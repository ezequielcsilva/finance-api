using Finance.Modules.Ledgers.Application.Export.GetExportTransactions;

namespace Finance.Modules.Ledgers.Application.Export;

public interface IGetExportTransactionsRepository
{
    Task<IReadOnlyList<ExportTransactionDto>> GetForExportAsync(
        Guid tenantId,
        DateOnly from,
        DateOnly to,
        Guid? accountId,
        Guid? ledgerId,
        CancellationToken cancellationToken = default);
}

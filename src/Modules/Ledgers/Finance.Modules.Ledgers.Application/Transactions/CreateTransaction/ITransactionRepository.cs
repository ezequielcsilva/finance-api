using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task<Transaction?> FindByIdAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetByAccountAndDateRangeAsync(
        Guid tenantId,
        Guid accountId,
        DateOnly from,
        DateOnly to,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}

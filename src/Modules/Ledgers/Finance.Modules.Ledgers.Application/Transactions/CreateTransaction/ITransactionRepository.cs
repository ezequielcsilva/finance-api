using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task<Transaction?> FindByIdAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<Guid, LinkedTransactionInfo>> GetLinkedInfoByIdsAsync(Guid tenantId, IEnumerable<Guid> transactionIds, CancellationToken cancellationToken = default);
    Task<bool> ExistsByAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);

    Task<decimal> GetBalanceByAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);

    Task DeleteAllByAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetByAccountAndDateRangeAsync(
        Guid tenantId,
        Guid accountId,
        DateOnly from,
        DateOnly to,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> CountByTenantAndMonthAsync(Guid tenantId, int year, int month, CancellationToken cancellationToken = default);

    Task<decimal> GetSpentByCategoryInPeriodAsync(Guid tenantId, Guid categoryId, int year, int month, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica se já existe transação com mesma conta, data, valor e descrição (para matching/deduplicação no import).
    /// Exclui transferências e estornos.
    /// </summary>
    Task<bool> ExistsMatchingAsync(
        Guid tenantId,
        Guid accountId,
        DateOnly occurredDate,
        decimal amount,
        string description,
        CancellationToken cancellationToken = default);

    void Remove(Transaction transaction);
}

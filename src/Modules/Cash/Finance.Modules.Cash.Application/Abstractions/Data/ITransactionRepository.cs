using Finance.Modules.Cash.Domain.Transactions;

namespace Finance.Modules.Cash.Application.Abstractions.Data;

public interface ITransactionRepository
{
    Task<bool> ExistsAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default);

    Task<Transaction?> FindByIdAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default);

    /// <summary>Finds transaction scoped by ledger (via Account). Returns null if transaction's account belongs to another ledger.</summary>
    Task<Transaction?> FindByIdAndLedgerAsync(Guid tenantId, Guid ledgerId, Guid transactionId, CancellationToken cancellationToken = default);

    Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);

    void Remove(Transaction transaction);

    Task AddTagsAsync(Guid transactionId, IReadOnlyList<Guid> tagIds, CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, IReadOnlyList<Guid>>> GetTagIdsByTransactionIdsAsync(
        IReadOnlyList<Guid> transactionIds,
        CancellationToken cancellationToken = default);
    Task<int> CountByTenantAndMonthAsync(Guid tenantId, int year, int month, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetByAccountAndDateRangeAsync(
        Guid tenantId,
        Guid accountId,
        DateOnly from,
        DateOnly to,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetByTenantAndDateRangeAsync(
        Guid tenantId,
        Guid? accountId,
        DateOnly from,
        DateOnly to,
        int take,
        CancellationToken cancellationToken = default);
}

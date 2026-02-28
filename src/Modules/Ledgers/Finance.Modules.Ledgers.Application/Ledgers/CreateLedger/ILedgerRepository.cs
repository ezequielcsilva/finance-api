using Finance.Modules.Ledgers.Domain.Ledgers;

namespace Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;

public interface ILedgerRepository
{
    Task AddAsync(Ledger ledger, CancellationToken cancellationToken = default);
    Task<Ledger?> FindByIdAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default);
    Task<Ledger?> GetFirstForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Ledger?> GetByTenantAndTypeAsync(Guid tenantId, LedgerType type, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ledger>> GetAllForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    void Remove(Ledger ledger);
}

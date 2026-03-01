using Finance.Modules.Cash.Domain.Ledgers;

namespace Finance.Modules.Cash.Application.Abstractions.Data;

public interface ILedgerRepository
{
    Task AddAsync(Ledger ledger, CancellationToken cancellationToken = default);
    Task<Ledger?> FindByIdAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default);
    Task<Ledger?> FindByBusinessEntityIdAsync(Guid tenantId, Guid businessEntityId, CancellationToken cancellationToken = default);
    Task<Ledger?> GetByTenantAndTypeAsync(Guid tenantId, LedgerType type, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ledger>> GetAllForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
}

using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Bills;

public interface IBillRepository
{
    Task AddAsync(Bill bill, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Bill>> GetByTenantAndLedgerAsync(Guid tenantId, Guid? ledgerId, CancellationToken cancellationToken = default);
}

using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Bills;

public interface IBillRepository
{
    Task AddAsync(Bill bill, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Bill>> GetByTenantAndLedgerAsync(Guid tenantId, Guid? ledgerId, CancellationToken cancellationToken = default);
}

using Finance.Modules.Ledgers.Domain.Bills;

namespace Finance.Modules.Ledgers.Application.Bills;

public interface IBillRepository
{
    Task AddAsync(Bill bill, CancellationToken cancellationToken = default);
    Task<Bill?> FindByIdAsync(Guid tenantId, Guid billId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByPaymentAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Bill>> GetByTenantAndLedgerAsync(Guid tenantId, Guid? ledgerId, CancellationToken cancellationToken = default);
    void Remove(Bill bill);
}

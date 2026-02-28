using Finance.Modules.Ledgers.Domain.Bills;

namespace Finance.Modules.Ledgers.Application.Bills;

public interface IBillPaymentRepository
{
    Task AddAsync(BillPayment billPayment, CancellationToken cancellationToken = default);
    Task<BillPayment?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsForBillAndDateAsync(Guid tenantId, Guid billId, DateOnly plannedDate, CancellationToken cancellationToken = default);
}

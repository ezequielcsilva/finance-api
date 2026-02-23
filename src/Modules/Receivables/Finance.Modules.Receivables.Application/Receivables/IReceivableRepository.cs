using Finance.Modules.Receivables.Domain.Receivables;

namespace Finance.Modules.Receivables.Application.Receivables;

public interface IReceivableRepository
{
    Task AddAsync(Receivable receivable, CancellationToken cancellationToken = default);
    Task<Receivable?> FindByIdAsync(Guid tenantId, Guid receivableId, CancellationToken cancellationToken = default);
    Task<Receivable?> FindByIdWithCustomerAsync(Guid tenantId, Guid receivableId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Receivable>> GetWithCustomerAsync(
        Guid tenantId,
        Guid? ledgerId,
        ReceivableStatus? status,
        DateOnly? dueFrom,
        DateOnly? dueTo,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByCustomerAsync(Guid tenantId, Guid customerId, CancellationToken cancellationToken = default);
}

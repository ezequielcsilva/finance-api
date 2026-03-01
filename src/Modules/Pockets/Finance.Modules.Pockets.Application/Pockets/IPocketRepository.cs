using Finance.Modules.Pockets.Domain.Pockets;

namespace Finance.Modules.Pockets.Application.Pockets;

public interface IPocketRepository
{
    Task AddAsync(Pocket pocket, CancellationToken cancellationToken = default);
    Task<Pocket?> FindByIdAsync(Guid tenantId, Guid pocketId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Pocket>> GetByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Pocket>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default);
    void Remove(Pocket pocket);
}

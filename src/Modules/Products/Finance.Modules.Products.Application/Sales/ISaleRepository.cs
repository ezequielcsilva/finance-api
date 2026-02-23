using Finance.Modules.Products.Domain.Sales;

namespace Finance.Modules.Products.Application.Sales;

public interface ISaleRepository
{
    Task AddAsync(Sale sale, CancellationToken cancellationToken = default);
    Task<Sale?> FindByIdWithItemsAsync(Guid tenantId, Guid saleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Sale>> GetByTenantAsync(Guid tenantId, DateTime? fromUtc, DateTime? toUtc, CancellationToken cancellationToken = default);
}

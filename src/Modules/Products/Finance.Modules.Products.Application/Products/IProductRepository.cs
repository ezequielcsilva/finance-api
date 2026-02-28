using Finance.Modules.Products.Domain.Products;

namespace Finance.Modules.Products.Application.Products;

public interface IProductRepository
{
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    Task<Product?> FindByIdAsync(Guid tenantId, Guid productId, CancellationToken cancellationToken = default);
    Task<Product?> FindBySkuAsync(Guid tenantId, string sku, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    void Remove(Product product);
}

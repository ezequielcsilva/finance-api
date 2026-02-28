using Finance.Modules.Products.Application.Products;
using Finance.Modules.Products.Domain.Products;
using Finance.Modules.Products.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Products.Infrastructure.Products;

internal sealed class ProductRepository : IProductRepository
{
    private readonly ProductsDbContext _dbContext;

    public ProductRepository(ProductsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _dbContext.Products.AddAsync(product, cancellationToken);
    }

    public async Task<Product?> FindByIdAsync(Guid tenantId, Guid productId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == productId, cancellationToken)
;
    }

    public async Task<Product?> FindBySkuAsync(Guid tenantId, string sku, CancellationToken cancellationToken = default)
    {
        string normalizedSku = sku.Trim().ToUpperInvariant();
        return await _dbContext.Products
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Sku == normalizedSku, cancellationToken)
;
    }

    public async Task<IReadOnlyList<Product>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .Where(p => p.TenantId == tenantId)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken)
;
    }

    public void Remove(Product product)
    {
        _dbContext.Products.Remove(product);
    }
}

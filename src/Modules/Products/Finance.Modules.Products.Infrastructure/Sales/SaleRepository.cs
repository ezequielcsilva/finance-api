using Finance.Modules.Products.Application.Sales;
using Finance.Modules.Products.Domain.Sales;
using Finance.Modules.Products.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Products.Infrastructure.Sales;

internal sealed class SaleRepository : ISaleRepository
{
    private readonly ProductsDbContext _dbContext;

    public SaleRepository(ProductsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _dbContext.Sales.AddAsync(sale, cancellationToken);
    }

    public async Task<Sale?> FindByIdWithItemsAsync(Guid tenantId, Guid saleId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Id == saleId, cancellationToken)
;
    }

    public async Task<IReadOnlyList<Sale>> GetByTenantAsync(Guid tenantId, DateTime? fromUtc, DateTime? toUtc, CancellationToken cancellationToken = default)
    {
        IQueryable<Sale> query = _dbContext.Sales
            .Include(s => s.Items)
            .Where(s => s.TenantId == tenantId);

        if (fromUtc.HasValue)
        {
            query = query.Where(s => s.OccurredAtUtc >= fromUtc.Value);
        }

        if (toUtc.HasValue)
        {
            query = query.Where(s => s.OccurredAtUtc <= toUtc.Value);
        }

        return await query
            .OrderByDescending(s => s.OccurredAtUtc)
            .ToListAsync(cancellationToken)
;
    }
}

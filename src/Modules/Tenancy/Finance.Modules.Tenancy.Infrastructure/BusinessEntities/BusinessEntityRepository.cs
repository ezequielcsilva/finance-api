using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.BusinessEntities;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenancy.Infrastructure.BusinessEntities;

internal sealed class BusinessEntityRepository : IBusinessEntityRepository
{
    private readonly TenancyDbContext _dbContext;

    public BusinessEntityRepository(TenancyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(BusinessEntity entity, CancellationToken cancellationToken = default)
    {
        await _dbContext.BusinessEntities.AddAsync(entity, cancellationToken);
    }

    public async Task<BusinessEntity?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.BusinessEntities
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.Id == id, cancellationToken)
;
    }

    public async Task<IReadOnlyList<BusinessEntity>> GetAllForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.BusinessEntities
            .Where(e => e.TenantId == tenantId)
            .OrderBy(e => e.Name)
            .ToListAsync(cancellationToken)
;
    }
}

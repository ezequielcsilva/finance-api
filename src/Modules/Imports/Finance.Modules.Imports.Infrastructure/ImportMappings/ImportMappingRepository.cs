using Finance.Modules.Imports.Application.ImportMappings;
using Finance.Modules.Imports.Domain;
using Finance.Modules.Imports.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Imports.Infrastructure.ImportMappings;

internal sealed class ImportMappingRepository : IImportMappingRepository
{
    private readonly ImportsDbContext _dbContext;

    public ImportMappingRepository(ImportsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ImportMapping>> GetAllByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportMappings
            .AsNoTracking()
            .Where(m => m.TenantId == tenantId)
            .OrderBy(m => m.SourceKey)
            .ToListAsync(cancellationToken)
;
    }

    public async Task<ImportMapping?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportMappings
            .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.Id == id, cancellationToken)
;
    }

    public async Task<ImportMapping?> GetBySourceKeyAsync(Guid tenantId, string sourceKey, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportMappings
            .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.SourceKey == sourceKey, cancellationToken)
;
    }

    public async Task AddAsync(ImportMapping mapping, CancellationToken cancellationToken = default)
    {
        await _dbContext.ImportMappings.AddAsync(mapping, cancellationToken);
    }
}

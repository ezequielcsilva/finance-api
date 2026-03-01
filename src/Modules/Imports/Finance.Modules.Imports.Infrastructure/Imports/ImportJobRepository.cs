using Finance.Modules.Imports.Application.Imports;
using Finance.Modules.Imports.Domain;
using Finance.Modules.Imports.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Imports.Infrastructure.Imports;

internal sealed class ImportJobRepository : IImportJobRepository
{
    private readonly ImportsDbContext _dbContext;

    public ImportJobRepository(ImportsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(ImportJob job, CancellationToken cancellationToken = default)
    {
        await _dbContext.ImportJobs.AddAsync(job, cancellationToken);
    }

    public async Task<ImportJob?> FindByIdAsync(Guid tenantId, Guid jobId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportJobs
            .FirstOrDefaultAsync(j => j.TenantId == tenantId && j.Id == jobId, cancellationToken)
;
    }

    public async Task<ImportMapping?> FindMappingAsync(Guid tenantId, Guid mappingId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportMappings
            .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.Id == mappingId, cancellationToken)
;
    }
}

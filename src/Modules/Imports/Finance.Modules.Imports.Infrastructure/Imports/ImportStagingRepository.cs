using Finance.Modules.Imports.Application.Imports;
using Finance.Modules.Imports.Domain;
using Finance.Modules.Imports.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Imports.Infrastructure.Imports;

internal sealed class ImportStagingRepository : IImportStagingRepository
{
    private readonly ImportsDbContext _dbContext;

    public ImportStagingRepository(ImportsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddRangeAsync(IEnumerable<ImportStaging> items, CancellationToken cancellationToken = default)
    {
        await _dbContext.ImportStaging.AddRangeAsync(items, cancellationToken);
    }

    public async Task<IReadOnlyList<ImportStaging>> ListByJobIdAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportStaging
            .Where(s => s.JobId == jobId)
            .OrderBy(s => s.RowIndex)
            .ToListAsync(cancellationToken)
;
    }
}

using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.FinancialInsights;

internal sealed class AiAdviceLogRepository : IAiAdviceLogRepository
{
    private readonly LedgerDbContext _dbContext;

    public AiAdviceLogRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(AiAdviceLog log, CancellationToken cancellationToken = default)
    {
        await _dbContext.AiAdviceLogs.AddAsync(log, cancellationToken).ConfigureAwait(false);
    }

    public async Task<AiAdviceLog?> GetLatestByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AiAdviceLogs
            .Where(l => l.TenantId == tenantId)
            .OrderByDescending(l => l.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}

using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Domain;
using Finance.Modules.Ledger.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledger.Infrastructure.FinancialInsights;

internal sealed class AiAdviceLogRepository : IAiAdviceLogRepository
{
    private readonly LedgerDbContext _dbContext;

    public AiAdviceLogRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(AiAdviceLog log, CancellationToken cancellationToken = default)
    {
        await _dbContext.AiAdviceLogs.AddAsync(log, cancellationToken);
    }

    public async Task<AiAdviceLog?> GetLatestByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AiAdviceLogs
            .Where(l => l.TenantId == tenantId)
            .OrderByDescending(l => l.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
    }
}

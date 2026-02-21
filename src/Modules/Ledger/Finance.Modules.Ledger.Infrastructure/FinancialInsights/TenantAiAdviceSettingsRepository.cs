using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Domain;
using Finance.Modules.Ledger.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledger.Infrastructure.FinancialInsights;

internal sealed class TenantAiAdviceSettingsRepository : ITenantAiAdviceSettingsRepository
{
    private readonly LedgerDbContext _dbContext;

    public TenantAiAdviceSettingsRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TenantAiAdviceSettings?> FindByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TenantAiAdviceSettings
            .FirstOrDefaultAsync(s => s.TenantId == tenantId, cancellationToken);
    }

    public async Task AddAsync(TenantAiAdviceSettings settings, CancellationToken cancellationToken = default)
    {
        await _dbContext.TenantAiAdviceSettings.AddAsync(settings, cancellationToken);
    }
}

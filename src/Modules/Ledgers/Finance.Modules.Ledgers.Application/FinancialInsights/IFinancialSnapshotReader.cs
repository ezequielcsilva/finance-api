namespace Finance.Modules.Ledgers.Application.FinancialInsights;

public interface IFinancialSnapshotReader
{
    Task<FinancialSnapshot?> ReadAsync(Guid tenantId, CancellationToken cancellationToken = default);
}

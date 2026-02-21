namespace Finance.Modules.Ledger.Application.FinancialInsights;

public interface IFinancialSnapshotReader
{
    Task<FinancialSnapshot?> ReadAsync(Guid tenantId, CancellationToken cancellationToken = default);
}

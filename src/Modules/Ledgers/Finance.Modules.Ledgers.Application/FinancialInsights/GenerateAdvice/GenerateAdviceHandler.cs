using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.FinancialInsights;

namespace Finance.Modules.Ledgers.Application.FinancialInsights.GenerateAdvice;

public sealed class GenerateAdviceHandler : ICommandHandler<GenerateAdviceCommand, GenerateAdviceResponse>
{
    private readonly IFinancialInsightsOrchestrator _orchestrator;
    private readonly IFinancialSnapshotReader _snapshotReader;
    private readonly ICurrentTenant _currentTenant;

    public GenerateAdviceHandler(
        IFinancialInsightsOrchestrator orchestrator,
        IFinancialSnapshotReader snapshotReader,
        ICurrentTenant currentTenant)
    {
        _orchestrator = orchestrator;
        _snapshotReader = snapshotReader;
        _currentTenant = currentTenant;
    }

    public async Task<Result<GenerateAdviceResponse>> Handle(GenerateAdviceCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        await _orchestrator.RefreshAlertsForTenantAsync(
            tenantId,
            FinancialInsightsTrigger.Manual,
            null,
            cancellationToken).ConfigureAwait(false);

        FinancialSnapshot? snapshot = await _snapshotReader.ReadAsync(tenantId, cancellationToken).ConfigureAwait(false);
        string snapshotHash = snapshot is not null ? FinancialSnapshotHash.Compute(snapshot) : string.Empty;

        return Result.Success(new GenerateAdviceResponse(snapshotHash, Queued: true));
    }
}

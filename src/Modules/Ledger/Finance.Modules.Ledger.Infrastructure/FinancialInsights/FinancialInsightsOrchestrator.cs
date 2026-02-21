using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Domain;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Finance.Modules.Ledger.Infrastructure.FinancialInsights;

internal sealed class FinancialInsightsOrchestrator : IFinancialInsightsOrchestrator
{
    private readonly IFinancialSnapshotReader _snapshotReader;
    private readonly IAlertRepository _alertRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly IBackgroundAdviceQueue _adviceQueue;
    private readonly ITenantAiAdviceSettingsRepository _settingsRepository;
    private readonly IOptions<FinancialInsightsOptions> _options;
    private readonly ILogger<FinancialInsightsOrchestrator> _logger;

    public FinancialInsightsOrchestrator(
        IFinancialSnapshotReader snapshotReader,
        IAlertRepository alertRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        IBackgroundAdviceQueue adviceQueue,
        ITenantAiAdviceSettingsRepository settingsRepository,
        IOptions<FinancialInsightsOptions> options,
        ILogger<FinancialInsightsOrchestrator> logger)
    {
        _snapshotReader = snapshotReader;
        _alertRepository = alertRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _adviceQueue = adviceQueue;
        _settingsRepository = settingsRepository;
        _options = options;
        _logger = logger;
    }

    public Task RefreshAlertsAsync(
        FinancialInsightsTrigger trigger,
        decimal? transactionAmount = null,
        CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.TenantId;
        if (!tenantId.HasValue) return Task.CompletedTask;
        return RefreshAlertsForTenantAsync(tenantId.Value, trigger, transactionAmount, cancellationToken);
    }

    public async Task RefreshAlertsForTenantAsync(
        Guid tenantId,
        FinancialInsightsTrigger trigger,
        decimal? transactionAmount = null,
        CancellationToken cancellationToken = default)
    {
        var snapshot = await _snapshotReader.ReadAsync(tenantId, cancellationToken);
        if (snapshot is null) return;

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var alerts = FinancialRulesEngine.Evaluate(snapshot);
        sw.Stop();
        FinancialInsightsMetrics.RulesEngineDurationMs.Record(sw.ElapsedMilliseconds);
        FinancialInsightsMetrics.AlertsGeneratedTotal.Add(alerts.Count, new KeyValuePair<string, object?>("trigger", trigger.ToString()));

        var snapshotHash = FinancialSnapshotHash.Compute(snapshot);

        await _alertRepository.DeactivateByTenantAsync(tenantId, cancellationToken);

        var entities = alerts.Select(a => Alert.Create(
            tenantId,
            snapshotHash,
            a.Severity,
            a.Code,
            a.MessageTemplateKey,
            a.Data,
            System.Text.Json.JsonSerializer.Serialize(a.SuggestedActions))).ToList();

        await _alertRepository.AddRangeAsync(entities, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Refreshed {Count} alerts for tenant {TenantId} with trigger {Trigger}",
            entities.Count,
            tenantId,
            trigger);

        EnqueueAdviceIfEligibleInternal(snapshot, trigger, transactionAmount);
    }

    public void EnqueueAdviceIfEligibleAsync(FinancialInsightsTrigger trigger, decimal? transactionAmount = null)
    {
        var tenantId = _currentTenant.TenantId;
        if (!tenantId.HasValue) return;

        _ = Task.Run(async () =>
        {
            try
            {
                var snapshot = await _snapshotReader.ReadAsync(tenantId!.Value, CancellationToken.None);
                if (snapshot is null) return;

                EnqueueAdviceIfEligibleInternal(snapshot, trigger, transactionAmount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enqueueing advice for tenant {TenantId}", tenantId.Value);
            }
        });
    }

    private void EnqueueAdviceIfEligibleInternal(FinancialSnapshot snapshot, FinancialInsightsTrigger trigger, decimal? transactionAmount)
    {
        var opts = _options.Value;
        var threshold = opts.LargeTransactionAmountThreshold;
        var monthlyThreshold = opts.MonthlyCommitmentIncreasePctThreshold;
        var billsThreshold = opts.BillsCluster15To20RatioThreshold;

        if (!AiAdviceTriggerEvaluator.ShouldTriggerAiAdvice(
            snapshot, trigger, monthlyThreshold, billsThreshold, threshold, transactionAmount))
        {
            return;
        }

        _adviceQueue.EnqueueAsync(new AdviceQueueItem(snapshot.TenantId, trigger, snapshot)).AsTask().GetAwaiter().GetResult();
        _logger.LogInformation("Enqueued AI advice for tenant {TenantId} with trigger {Trigger}", snapshot.TenantId, trigger);
    }
}

using System.Text.Json;
using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Domain;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Finance.Modules.Ledger.Infrastructure.FinancialInsights;

internal sealed class AiAdviceService : IAiAdviceService
{
    private readonly IAiAdviceLogRepository _logRepository;
    private readonly ITenantAiAdviceSettingsRepository _settingsRepository;
    private readonly IAiAdviceProvider _provider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOptions<FinancialInsightsOptions> _options;
    private readonly ILogger<AiAdviceService> _logger;

    public AiAdviceService(
        IAiAdviceLogRepository logRepository,
        ITenantAiAdviceSettingsRepository settingsRepository,
        IAiAdviceProvider provider,
        IUnitOfWork unitOfWork,
        IOptions<FinancialInsightsOptions> options,
        ILogger<AiAdviceService> logger)
    {
        _logRepository = logRepository;
        _settingsRepository = settingsRepository;
        _provider = provider;
        _unitOfWork = unitOfWork;
        _options = options;
        _logger = logger;
    }

    public async Task<AiAdviceResult> GenerateAdviceAsync(
        Guid tenantId,
        FinancialInsightsTrigger trigger,
        FinancialSnapshot snapshot,
        CancellationToken cancellationToken = default)
    {
        var snapshotHash = FinancialSnapshotHash.Compute(snapshot);

        var settings = await _settingsRepository.FindByTenantAsync(tenantId, cancellationToken);
        if (settings is null)
        {
            settings = TenantAiAdviceSettings.Create(tenantId,
                _options.Value.MinHoursBetweenAiCalls,
                _options.Value.MonthlyCommitmentIncreasePctThreshold,
                _options.Value.BillsCluster15To20RatioThreshold,
                _options.Value.CardUtilizationPctThreshold,
                _options.Value.LargeTransactionAmountThreshold);
            await _settingsRepository.AddAsync(settings, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var lastLog = await _logRepository.GetLatestByTenantAsync(tenantId, cancellationToken);

        if (lastLog is not null && lastLog.SnapshotHash == snapshotHash)
        {
            _logger.LogInformation("AI advice skipped for tenant {TenantId}: dedupe (same snapshot hash)", tenantId);
            FinancialInsightsMetrics.AiCallsSkippedTotal.Add(1, new KeyValuePair<string, object?>("reason", "dedupe"));
            return new AiAdviceResult(true, SkippedByDedupe: true, SkippedByRateLimit: false, snapshotHash, null);
        }

        var minHours = settings.MinHoursBetweenCalls;
        if (lastLog is not null && (DateTime.UtcNow - lastLog.CreatedAtUtc).TotalHours < minHours)
        {
            _logger.LogInformation(
                "AI advice skipped for tenant {TenantId}: rate limit (last call {Hours}h ago, min {MinHours}h)",
                tenantId, (DateTime.UtcNow - lastLog.CreatedAtUtc).TotalHours, minHours);
            FinancialInsightsMetrics.AiCallsSkippedTotal.Add(1, new KeyValuePair<string, object?>("reason", "rate_limit"));
            return new AiAdviceResult(true, SkippedByDedupe: false, SkippedByRateLimit: true, snapshotHash, null);
        }

        var prompt = BuildPrompt(snapshot);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var providerResult = await _provider.GetAdviceAsync(prompt, cancellationToken);
        sw.Stop();
        FinancialInsightsMetrics.AiAdviceDurationMs.Record(sw.ElapsedMilliseconds);

        if (!providerResult.Success)
        {
            _logger.LogWarning("AI provider failed for tenant {TenantId}", tenantId);
            return new AiAdviceResult(false, false, false, snapshotHash, null);
        }

        var log = AiAdviceLog.Create(
            tenantId,
            snapshotHash,
            trigger.ToString(),
            providerResult.PromptTokens,
            providerResult.CompletionTokens,
            providerResult.ResponseSummary ?? string.Empty);

        await _logRepository.AddAsync(log, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "AI advice generated for tenant {TenantId}, trigger {Trigger}, tokens {Prompt}/{Completion}",
            tenantId, trigger, providerResult.PromptTokens, providerResult.CompletionTokens);

        return new AiAdviceResult(
            true,
            false,
            false,
            snapshotHash,
            providerResult.ResponseSummary);
    }

    private static string BuildPrompt(FinancialSnapshot snapshot)
    {
        var payload = new
        {
            totalBalance = Math.Round(snapshot.TotalBalance, 2),
            obligations30d = Math.Round(snapshot.Obligations30d, 2),
            projectedFreeCash30d = Math.Round(snapshot.ProjectedFreeCash30d, 2),
            monthlyCommitment = Math.Round(snapshot.MonthlyCommitment, 2),
            ledgers = snapshot.LedgerBalances.Select(l => new { l.LedgerName, l.Balance }),
            creditCards = snapshot.CreditCards.Select(c => new
            {
                c.Name,
                c.CreditLimit,
                c.CurrentBalance,
                utilization = c.CreditLimit > 0 ? Math.Round(c.CurrentBalance / c.CreditLimit.Value * 100, 1) : null
            }),
            goals = snapshot.Goals.Where(g => g.IsActive).Select(g => new
            {
                g.Name,
                g.MonthlyContribution,
                g.TargetAmount
            })
        };

        return $$"""
            Você é um assistente financeiro. Analise os dados abaixo e dê 2-3 dicas práticas e objetivas em português.
            Seja breve e acionável.

            Dados:
            {{JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true })}}
            """;
    }
}

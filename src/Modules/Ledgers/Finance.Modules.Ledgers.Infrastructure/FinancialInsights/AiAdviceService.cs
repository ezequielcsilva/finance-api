using System.Text.Json;
using Finance.Common.Application.Clock;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Finance.Modules.Ledgers.Infrastructure.FinancialInsights;

internal sealed class AiAdviceService : IAiAdviceService
{
    private static readonly JsonSerializerOptions IndentedJsonOptions = new() { WriteIndented = true };

    private readonly IAiAdviceLogRepository _logRepository;
    private readonly ITenantAiAdviceSettingsRepository _settingsRepository;
    private readonly IAiAdviceProvider _provider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOptions<FinancialInsightsOptions> _options;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ILogger<AiAdviceService> _logger;

    public AiAdviceService(
        IAiAdviceLogRepository logRepository,
        ITenantAiAdviceSettingsRepository settingsRepository,
        IAiAdviceProvider provider,
        IUnitOfWork unitOfWork,
        IOptions<FinancialInsightsOptions> options,
        IDateTimeProvider dateTimeProvider,
        ILogger<AiAdviceService> logger)
    {
        _logRepository = logRepository;
        _settingsRepository = settingsRepository;
        _provider = provider;
        _unitOfWork = unitOfWork;
        _options = options;
        _dateTimeProvider = dateTimeProvider;
        _logger = logger;
    }

    public async Task<AiAdviceResult> GenerateAdviceAsync(
        Guid tenantId,
        FinancialInsightsTrigger trigger,
        FinancialSnapshot snapshot,
        CancellationToken cancellationToken = default)
    {
        string snapshotHash = FinancialSnapshotHash.Compute(snapshot);

        TenantAiAdviceSettings? settings = await _settingsRepository.FindByTenantAsync(tenantId, cancellationToken);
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

        AiAdviceLog? lastLog = await _logRepository.GetLatestByTenantAsync(tenantId, cancellationToken);

        if (lastLog is not null && lastLog.SnapshotHash == snapshotHash)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("AI advice skipped for tenant {TenantId}: dedupe (same snapshot hash)", tenantId);
            }
            FinancialInsightsMetrics.AiCallsSkippedTotal.Add(1, new KeyValuePair<string, object?>("reason", "dedupe"));
            return new AiAdviceResult(true, SkippedByDedupe: true, SkippedByRateLimit: false, snapshotHash, null);
        }

        int minHours = settings.MinHoursBetweenCalls;
        if (lastLog is not null && (_dateTimeProvider.UtcNow - lastLog.CreatedAtUtc).TotalHours < minHours)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                double hoursSince = (_dateTimeProvider.UtcNow - lastLog.CreatedAtUtc).TotalHours;
                _logger.LogInformation(
                    "AI advice skipped for tenant {TenantId}: rate limit (last call {Hours}h ago, min {MinHours}h)",
                    tenantId, hoursSince, minHours);
            }
            FinancialInsightsMetrics.AiCallsSkippedTotal.Add(1, new KeyValuePair<string, object?>("reason", "rate_limit"));
            return new AiAdviceResult(true, SkippedByDedupe: false, SkippedByRateLimit: true, snapshotHash, null);
        }

        string prompt = BuildPrompt(snapshot);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        AiAdviceProviderResult providerResult = await _provider.GetAdviceAsync(prompt, cancellationToken);
        sw.Stop();
        FinancialInsightsMetrics.AiAdviceDurationMs.Record(sw.ElapsedMilliseconds);

        if (!providerResult.Success)
        {
            if (_logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning("AI provider failed for tenant {TenantId}", tenantId);
            }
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

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation(
                "AI advice generated for tenant {TenantId}, trigger {Trigger}, tokens {Prompt}/{Completion}",
                tenantId, trigger, providerResult.PromptTokens, providerResult.CompletionTokens);
        }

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
                utilization = c.CreditLimit > 0 ? (decimal?)Math.Round(c.CurrentBalance / c.CreditLimit.Value * 100, 1) : null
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
            {{JsonSerializer.Serialize(payload, IndentedJsonOptions)}}
            """;
    }
}

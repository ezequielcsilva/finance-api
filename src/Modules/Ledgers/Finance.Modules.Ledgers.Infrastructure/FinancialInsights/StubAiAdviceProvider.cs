using Finance.Modules.Ledgers.Application.FinancialInsights;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Finance.Modules.Ledgers.Infrastructure.FinancialInsights;

internal sealed class StubAiAdviceProvider : IAiAdviceProvider
{
    private readonly IOptions<FinancialInsightsOptions> _options;
    private readonly ILogger<StubAiAdviceProvider> _logger;

    public StubAiAdviceProvider(IOptions<FinancialInsightsOptions> options, ILogger<StubAiAdviceProvider> logger)
    {
        _options = options;
        _logger = logger;
    }

    public Task<AiAdviceProviderResult> GetAdviceAsync(string prompt, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(_options.Value.AiProviderApiKey) || string.IsNullOrEmpty(_options.Value.AiProviderBaseUrl))
        {
            _logger.LogDebug("AI provider not configured, returning stub response");
            return Task.FromResult(new AiAdviceProviderResult(
                Success: true,
                ResponseSummary: "Dica financeira placeholder: revise seus gastos mensais e mantenha uma reserva de emergência.",
                PromptTokens: 0,
                CompletionTokens: 0));
        }

        // Provedor HTTP será implementado para produção; por ora retorna resposta stub.
        _logger.LogWarning("AI provider configured but StubAiAdviceProvider is registered. Implement HTTP provider for production.");
        return Task.FromResult(new AiAdviceProviderResult(
            Success: true,
            ResponseSummary: "Configure um provedor HTTP para chamadas reais à IA.",
            PromptTokens: null,
            CompletionTokens: null));
    }
}

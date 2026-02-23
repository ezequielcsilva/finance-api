using System.Net.Http.Json;
using System.Text.Json;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Finance.Modules.Ledgers.Infrastructure.FinancialInsights;

internal sealed class HttpAiAdviceProvider : IAiAdviceProvider
{
    private readonly HttpClient _httpClient;
    private readonly FinancialInsightsOptions _options;
    private readonly ILogger<HttpAiAdviceProvider> _logger;

    public HttpAiAdviceProvider(
        HttpClient httpClient,
        IOptions<FinancialInsightsOptions> options,
        ILogger<HttpAiAdviceProvider> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<AiAdviceProviderResult> GetAdviceAsync(string prompt, CancellationToken cancellationToken = default)
    {
        string? baseUrl = _options.AiProviderBaseUrl;
        string? apiKey = _options.AiProviderApiKey;

        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogDebug("AI provider not configured (missing base URL or API key)");
            return new AiAdviceProviderResult(
                Success: false,
                ResponseSummary: null,
                PromptTokens: null,
                CompletionTokens: null);
        }

        string url = baseUrl.TrimEnd('/') + "/v1/chat/completions";
        var request = new
        {
            model = _options.AiProviderModel,
            messages = new[]
            {
                new { role = "user", content = prompt }
            },
            max_tokens = 500
        };

        try
        {
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequest.Headers.Add("Authorization", $"Bearer {apiKey}");
            httpRequest.Content = JsonContent.Create(request);

            using HttpResponseMessage response = await _httpClient.SendAsync(
                httpRequest,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("AI provider returned {StatusCode} for Advice request", response.StatusCode);
                return new AiAdviceProviderResult(Success: false, null, null, null);
            }

            string json = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(json);

            JsonElement root = doc.RootElement;
            string? content = null;
            if (root.TryGetProperty("choices", out JsonElement choices) && choices.GetArrayLength() > 0)
            {
                JsonElement firstChoice = choices.EnumerateArray().First();
                if (firstChoice.TryGetProperty("message", out JsonElement message) &&
                    message.TryGetProperty("content", out JsonElement contentEl))
                {
                    content = contentEl.GetString();
                }
            }

            int? promptTokens = root.TryGetProperty("usage", out JsonElement usage) &&
                usage.TryGetProperty("prompt_tokens", out JsonElement pt)
                ? pt.GetInt32()
                : null;
            int? completionTokens = root.TryGetProperty("usage", out JsonElement usage2) &&
                usage2.TryGetProperty("completion_tokens", out JsonElement ct)
                ? ct.GetInt32()
                : null;

            if (string.IsNullOrWhiteSpace(content))
            {
                _logger.LogWarning("AI provider returned empty content");
                return new AiAdviceProviderResult(Success: false, null, promptTokens, completionTokens);
            }

            return new AiAdviceProviderResult(
                Success: true,
                content.Trim(),
                promptTokens,
                completionTokens);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AI provider request failed");
            return new AiAdviceProviderResult(Success: false, null, null, null);
        }
    }
}

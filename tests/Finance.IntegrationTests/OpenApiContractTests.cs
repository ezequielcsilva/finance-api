using System.Net;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Verifica que o contrato OpenAPI expõe os endpoints esperados pelo frontend.
/// Evita regressões quando alterações quebram contratos sem aviso.
/// </summary>
[Collection("Integration")]
public sealed class OpenApiContractTests : IClassFixture<FinanceApiFactory>
{
    private readonly HttpClient _client;

    public OpenApiContractTests(FinanceApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "Contract")]
    public async Task OpenApiDocument_IsValidAndContainsRequiredPaths()
    {
        HttpResponseMessage response = await _client.GetAsync("/swagger/v1/swagger.json");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        string json = await response.Content.ReadAsStringAsync();
        using JsonDocument doc = JsonDocument.Parse(json);

        JsonElement root = doc.RootElement;
        root.TryGetProperty("paths", out JsonElement paths).Should().BeTrue("o documento deve ter a chave paths");

        string[] requiredPaths =
        [
            "/api/v1/webhooks",
            "/api/v1/ledgers",
            "/api/v1/accounts",
            "/api/v1/transactions",
            "/api/v1/bills",
            "/api/v1/categories",
            "/api/v1/goals",
            "/api/v1/transfer-plans",
            "/api/v1/customers",
            "/api/v1/receivables",
            "/api/v1/category-budgets",
            "/api/v1/installment-plans",
            "/api/v1/cost-centers",
            "/api/v1/reconciliation/discrepancies",
            "/api/v1/export/transactions",
            "/api/v1/metrics/usage"
        ];

        foreach (string path in requiredPaths)
        {
            bool hasPath = paths.TryGetProperty(path, out _) ||
                paths.EnumerateObject().Any(p => p.Name.StartsWith(path + "/", StringComparison.Ordinal) || p.Name == path);
            hasPath.Should().BeTrue(
                "o contrato deve expor {0} (ou variação com parâmetros) para o frontend", path);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "Contract")]
    public async Task OpenApiDocument_HasValidInfo()
    {
        HttpResponseMessage response = await _client.GetAsync("/swagger/v1/swagger.json");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        string json = await response.Content.ReadAsStringAsync();
        using JsonDocument doc = JsonDocument.Parse(json);

        JsonElement root = doc.RootElement;
        root.TryGetProperty("info", out JsonElement info).Should().BeTrue("o documento deve ter info");

        info.TryGetProperty("title", out JsonElement title).Should().BeTrue();
        title.GetString().Should().Be("Finance API");

        info.TryGetProperty("version", out JsonElement version).Should().BeTrue();
        version.GetString().Should().Be("v1");
    }
}

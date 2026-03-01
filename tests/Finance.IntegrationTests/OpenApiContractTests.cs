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
        HttpResponseMessage response = await _client.GetAsync(new Uri("/openapi/v1.json", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        string json = await response.Content.ReadAsStringAsync();
        using JsonDocument doc = JsonDocument.Parse(json);

        JsonElement root = doc.RootElement;
        root.TryGetProperty("paths", out JsonElement paths).Should().BeTrue("o documento deve ter a chave paths");

        // Paths alvo por módulo. Rotas sob /api/v1 (cash/, taxonomy/, pockets/, etc).
        string[] requiredPaths =
        [
            "/api/v1/auth",
            "/api/v1/tenants",
            "/api/v1/memberships",
            "/api/v1/cash/ledgers",
            "/api/v1/cash/accounts",
            "/api/v1/cash/transactions",
            "/api/v1/cash/banks",
            "/api/v1/taxonomy/categories",
            "/api/v1/taxonomy/tags",
            "/api/v1/pockets",
            "/api/v1/credit-cards",
            "/api/v1/attachments",
            "/api/v1/reminders",
            "/api/v1/dashboard/monthly-summary",
            "/api/v1/dashboard/by-category"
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
        HttpResponseMessage response = await _client.GetAsync(new Uri("/openapi/v1.json", UriKind.Relative));
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        string json = await response.Content.ReadAsStringAsync();
        using JsonDocument doc = JsonDocument.Parse(json);

        JsonElement root = doc.RootElement;
        root.TryGetProperty("info", out JsonElement info).Should().BeTrue("o documento deve ter info");
        info.TryGetProperty("title", out JsonElement _).Should().BeTrue("info deve ter title");
        info.TryGetProperty("version", out JsonElement _).Should().BeTrue("info deve ter version");
    }
}

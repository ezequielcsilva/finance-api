using System.Net;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Testes de integração do módulo Ledgers. Padrão Evently: BaseIntegrationTest, CommandHelpers.
/// </summary>
public sealed class LedgersIntegrationTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetLedgers_WhenAuthenticated_Returns200()
    {
        await Factory.SeedTestDataAsync();

        HttpResponseMessage response = await HttpClient.GetAsync(new Uri("/api/v1/cash/ledgers", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetLedgers_WithoutTenantHeader_Returns403()
    {
        await Factory.SeedTestDataAsync();
        using HttpClient clientNoTenant = Factory.CreateClient();

        HttpResponseMessage response = await clientNoTenant.GetAsync(new Uri("/api/v1/cash/ledgers", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

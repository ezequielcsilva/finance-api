using System.Net;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

[Collection("Integration")]
public sealed class LedgersIntegrationTests : IClassFixture<FinanceApiFactory>
{
    private readonly FinanceApiFactory _factory;
    private readonly HttpClient _client;

    public LedgersIntegrationTests(FinanceApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Tenant-Id", FinanceApiFactory.TestTenantId.ToString());
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetLedgers_WhenAuthenticated_Returns200()
    {
        await _factory.SeedTestDataAsync();

        HttpResponseMessage response = await _client.GetAsync("/api/v1/ledgers");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetLedgers_WithoutTenantHeader_Returns403()
    {
        await _factory.SeedTestDataAsync();
        using HttpClient clientNoTenant = _factory.CreateClient();

        HttpResponseMessage response = await clientNoTenant.GetAsync("/api/v1/ledgers");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

using System.Net;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

[Collection("Integration")]
public sealed class HealthEndpointTests : IClassFixture<FinanceApiFactory>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(FinanceApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task Health_ReturnsHealthy()
    {
        HttpResponseMessage response = await _client.GetAsync(new Uri("/health", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}

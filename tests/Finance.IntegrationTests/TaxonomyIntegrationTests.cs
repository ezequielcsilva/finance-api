using System.Net;
using System.Net.Http.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Testes de integração do módulo Taxonomy (categories, tags).
/// </summary>
[Collection("Integration")]
public sealed class TaxonomyIntegrationTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetCategories_WhenAuthenticated_Returns200()
    {
        await Factory.SeedTestDataAsync();

        var response = await HttpClient.GetAsync("/api/v1/taxonomy/categories?type=Expense");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateCategory_WithValidPayload_Returns201()
    {
        await Factory.SeedTestDataAsync();

        var response = await HttpClient.PostAsJsonAsync("/api/v1/taxonomy/categories", new
        {
            Group = "expense",
            Name = "Alimentação",
            Type = 0
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetTags_WhenAuthenticated_Returns200()
    {
        await Factory.SeedTestDataAsync();

        var response = await HttpClient.GetAsync("/api/v1/taxonomy/tags");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateTag_WithValidPayload_Returns201()
    {
        await Factory.SeedTestDataAsync();

        var response = await HttpClient.PostAsJsonAsync("/api/v1/taxonomy/tags", new
        {
            Name = "tag-teste"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}

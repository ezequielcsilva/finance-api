using System.Net;
using System.Net.Http.Json;
using Finance.IntegrationTests.Abstractions;
using Finance.Modules.Cash.Application.Banks.GetBanks;
using Finance.Modules.Cash.Domain.Banks;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests.ReferenceSoftware;

/// <summary>
/// Testes de integração para validar o checklist de maturidade 3.1: Banks enriched + seed + GENERIC.
/// </summary>
[Collection("Integration")]
public sealed class BanksReferenceSoftwareTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task GetBanks_ReturnsEnrichedFieldsAndGeneric()
    {
        await Factory.SeedTestDataAsync();

        var response = await HttpClient.GetAsync("/api/v1/cash/banks");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var banks = await response.Content.ReadFromJsonAsync<BankResponse[]>();
        banks.Should().NotBeNull();
        banks!.Length.Should().BeGreaterThan(0);

        BankResponse generic = banks.Single(b => b.Code == DefaultBanks.GenericCode);
        generic.Id.Should().NotBeEmpty();
        generic.Name.Should().NotBeNullOrEmpty();
        generic.BrandColor.Should().NotBeNullOrEmpty();
        generic.CountryCode.Should().Be("BR");
        generic.DisplayName.Should().NotBeNullOrEmpty();

        foreach (BankResponse b in banks)
        {
            b.Id.Should().NotBeEmpty();
            b.Code.Should().NotBeNullOrEmpty();
            b.Name.Should().NotBeNullOrEmpty();
        }
    }
}

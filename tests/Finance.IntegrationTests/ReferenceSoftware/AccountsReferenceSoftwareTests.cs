using System.Net;
using System.Net.Http.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests.ReferenceSoftware;

/// <summary>
/// Testes de integração para validar o checklist de maturidade 3.2: Accounts visual + reject Pocket via /accounts.
/// POST /accounts com accountType=3 (Pocket) deve retornar 400.
/// </summary>
[Collection("Integration")]
public sealed class AccountsReferenceSoftwareTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task PostAccounts_WithAccountTypePocket_Returns400()
    {
        await Factory.SeedTestDataAsync();
        Guid ledgerId = await HttpClient.CreateLedgerAsync();

        var response = await HttpClient.PostAsJsonAsync("/api/v1/cash/accounts", new
        {
            LedgerId = ledgerId,
            Name = "Pocket inválido",
            AccountNumber = "POCKET",
            AccountType = 3
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}

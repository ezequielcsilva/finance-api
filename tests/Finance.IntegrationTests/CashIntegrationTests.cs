using System.Net;
using System.Net.Http.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Testes de integração do módulo Cash (ledgers, accounts, transactions, transfers).
/// </summary>
[Collection("Integration")]
public sealed class CashIntegrationTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetLedgers_WhenAuthenticated_Returns200()
    {
        await Factory.SeedTestDataAsync();

        var response = await HttpClient.GetAsync("/api/v1/cash/ledgers");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateLedger_WithValidPayload_Returns201()
    {
        await Factory.SeedTestDataAsync();

        var response = await HttpClient.PostAsJsonAsync("/api/v1/cash/ledgers", new
        {
            Type = 0,
            Name = "Ledger teste Cash"
        }); // 0=Personal

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateAccount_WithValidLedger_Returns201()
    {
        await Factory.SeedTestDataAsync();
        Guid ledgerId = await HttpClient.CreateLedgerAsync();

        var response = await HttpClient.PostAsJsonAsync("/api/v1/cash/accounts", new
        {
            LedgerId = ledgerId,
            Name = "Conta corrente",
            AccountNumber = "123"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetAccounts_WithLedgerId_ReturnsFiltered()
    {
        await Factory.SeedTestDataAsync();
        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        _ = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var response = await HttpClient.GetAsync($"/api/v1/cash/accounts?ledgerId={ledgerId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateTransaction_WithValidAccount_Returns201()
    {
        await Factory.SeedTestDataAsync();
        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var response = await HttpClient.PostAsJsonAsync("/api/v1/cash/transactions", new
        {
            AccountId = accountId,
            Amount = 100.50m,
            Description = "Transação teste",
            OccurredAtUtc = DateTime.UtcNow
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetBanks_Returns200()
    {
        await Factory.SeedTestDataAsync();

        var response = await HttpClient.GetAsync("/api/v1/cash/banks");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateTransferPjToPf_WithValidPayload_Returns200()
    {
        await Factory.SeedTestDataAsync();
        Guid personalLedgerId = await HttpClient.CreateLedgerAsync("Pessoal");
        Guid businessLedgerId = await HttpClient.CreateBusinessEntityAndGetLedgerAsync("Empresa Teste");
        Guid pjAccountId = await HttpClient.CreateCheckingAccountAsync(businessLedgerId);
        Guid pfAccountId = await HttpClient.CreateCheckingAccountAsync(personalLedgerId);

        var response = await HttpClient.PostAsJsonAsync("/api/v1/cash/transfers/pj-to-pf", new
        {
            PjAccountId = pjAccountId,
            PfAccountId = pfAccountId,
            Amount = 50m,
            Description = "Transferência teste",
            OccurredAtUtc = DateTime.UtcNow
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}

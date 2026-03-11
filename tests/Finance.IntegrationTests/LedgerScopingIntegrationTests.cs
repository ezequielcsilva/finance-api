using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Testes de integração que validam isolamento por ledger: mesmo tenant, ledger diferente => não retorna dados.
/// </summary>
[Collection("Integration")]
public sealed class LedgerScopingIntegrationTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "Security")]
    public async Task GetAccount_SameTenantDifferentLedger_Returns404()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerA = await HttpClient.CreateLedgerAsync("Ledger A");
        Guid ledgerB = await HttpClient.CreateLedgerAsync("Ledger B");
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerA);

        SetLedger(ledgerA);
        var responseA = await HttpClient.GetAsync($"/api/v1/cash/accounts/{accountId}");
        responseA.StatusCode.Should().Be(HttpStatusCode.OK);

        SetLedger(ledgerB);
        var responseB = await HttpClient.GetAsync($"/api/v1/cash/accounts/{accountId}");
        responseB.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "Security")]
    public async Task GetTransaction_SameTenantDifferentLedger_Returns404()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerA = await HttpClient.CreateLedgerAsync("Ledger A");
        Guid ledgerB = await HttpClient.CreateLedgerAsync("Ledger B");
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerA);
        Guid transactionId = await HttpClient.CreateTransactionAsync(accountId, -50m, "Transação teste");

        SetLedger(ledgerA);
        var responseA = await HttpClient.GetAsync($"/api/v1/cash/transactions/{transactionId}");
        responseA.StatusCode.Should().Be(HttpStatusCode.OK);

        SetLedger(ledgerB);
        var responseB = await HttpClient.GetAsync($"/api/v1/cash/transactions/{transactionId}");
        responseB.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "Security")]
    public async Task GetCard_SameTenantDifferentLedger_Returns404()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerA = await HttpClient.CreateLedgerAsync("Ledger A");
        Guid ledgerB = await HttpClient.CreateLedgerAsync("Ledger B");

        var createPayload = new
        {
            LedgerId = ledgerA,
            Name = "Cartão Ledger A",
            ClosingDay = 15,
            DueDay = 20,
        };

        var createResponse = await HttpClient.PostAsJsonAsync("/api/v1/credit-cards", createPayload);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await createResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        Guid cardId = body!.Id;

        SetLedger(ledgerA);
        var responseA = await HttpClient.GetAsync($"/api/v1/credit-cards/{cardId}");
        responseA.StatusCode.Should().Be(HttpStatusCode.OK);

        SetLedger(ledgerB);
        var responseB = await HttpClient.GetAsync($"/api/v1/credit-cards/{cardId}");
        responseB.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "Security")]
    public async Task GetAccount_WithoutLedgerHeader_Returns403()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        ClearLedger();
        var response = await HttpClient.GetAsync($"/api/v1/cash/accounts/{accountId}");
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private sealed record IdResponse(Guid Id);
}

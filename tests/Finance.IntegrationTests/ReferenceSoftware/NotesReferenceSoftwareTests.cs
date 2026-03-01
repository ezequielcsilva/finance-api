using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests.ReferenceSoftware;

/// <summary>
/// Testes de integração para validar o checklist de maturidade 3.4: Notes em transactions e charges.
/// </summary>
[Collection("Integration")]
public sealed class NotesReferenceSoftwareTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task PostTransaction_WithNotes_GetTransactionsReturnsNotes()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Notes Test");
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var createPayload = new
        {
            AccountId = accountId,
            Amount = -50.00m,
            Description = "Compra teste",
            OccurredAtUtc = DateTime.UtcNow,
            Notes = "Anotação importante para a transação"
        };

        var createResponse = await HttpClient.PostAsJsonAsync("/api/v1/cash/transactions", createPayload);
        createResponse.EnsureSuccessStatusCode();

        var createBody = await createResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        createBody.Should().NotBeNull();

        var getResponse = await HttpClient.GetAsync($"/api/v1/cash/accounts/{accountId}/transactions");
        getResponse.EnsureSuccessStatusCode();

        var result = await getResponse.Content.ReadFromJsonAsync<TransactionsResponse>(JsonOptions);
        result.Should().NotBeNull();
        result!.Items.Should().ContainSingle(t => t.Id == createBody!.Id && t.Notes == "Anotação importante para a transação");
    }

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task PostCharge_WithNotes_GetStatementsReturnsNotes()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Notes Charges Test");
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var cardPayload = new
        {
            LedgerId = ledgerId,
            Name = "Cartão Teste",
            ClosingDay = 15,
            DueDay = 20,
            PaymentAccountId = paymentAccountId,
            Color = "#000",
            Last4 = "9999"
        };

        var cardResponse = await HttpClient.PostAsJsonAsync("/api/v1/credit-cards", cardPayload);
        cardResponse.EnsureSuccessStatusCode();
        var cardBody = await cardResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        Guid cardId = cardBody!.Id;

        var chargePayload = new
        {
            Amount = -100.00m,
            Description = "Compra no cartão",
            OccurredAtUtc = new DateTime(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc),
            Notes = "Nota da compra no cartão de crédito"
        };

        var chargeResponse = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/charges", chargePayload);
        chargeResponse.EnsureSuccessStatusCode();

        var statementsResponse = await HttpClient.GetAsync($"/api/v1/credit-cards/{cardId}/statements");
        statementsResponse.EnsureSuccessStatusCode();

        var statements = await statementsResponse.Content.ReadFromJsonAsync<StatementWithCharges[]>(JsonOptions);
        statements.Should().NotBeNull();
        statements!.Length.Should().BeGreaterThan(0);

        var charges = statements.SelectMany(s => s.Charges).ToList();
        charges.Should().ContainSingle(c => c.Notes == "Nota da compra no cartão de crédito");
    }

    private sealed record IdResponse(Guid Id);

    private sealed record TransactionsResponse(TransactionItem[] Items, int TotalCount, int Page, int PageSize);

    private sealed record TransactionItem(Guid Id, decimal Amount, string? Description, DateTime OccurredAtUtc, Guid? CategoryId, Guid? TransferGroupId, string? TransferKind, string? Notes, Guid[] TagIds);

    private sealed record StatementWithCharges(Guid Id, int Year, int Month, ChargeItem[] Charges);

    private sealed record ChargeItem(Guid Id, decimal Amount, string? Description, DateTime OccurredAtUtc, Guid? CategoryId, string? Notes, Guid? InstallmentGroupId, int? InstallmentIndex, int? InstallmentCount);
}

using System.Net;
using System.Net.Http.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests.ReferenceSoftware;

/// <summary>
/// Testes de integração para validar o checklist de maturidade 3.3: Credit card visual + bankId.
/// </summary>
[Collection("Integration")]
public sealed class CreditCardsReferenceSoftwareTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task CreateCard_WithBankIdAndVisualFields_GetReturnsThem()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("CreditCards Test");
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var bankResponse = await HttpClient.GetAsync("/api/v1/cash/banks");
        bankResponse.EnsureSuccessStatusCode();
        var banks = await bankResponse.Content.ReadFromJsonAsync<BankInfo[]>();
        banks.Should().NotBeNull();
        Guid? bankId = banks!.Length > 0
            ? (banks!.FirstOrDefault(b => b.Code != "GENERIC")?.Id ?? banks[0].Id)
            : null;

        var createPayload = new
        {
            LedgerId = ledgerId,
            Name = "Cartão Nubank",
            ClosingDay = 15,
            DueDay = 20,
            PaymentAccountId = paymentAccountId,
            CreditLimit = 5000m,
            Color = "#820AD1",
            Last4 = "1234",
            Network = "Visa",
            CurrencyCode = "BRL",
            BankId = bankId
        };

        var createResponse = await HttpClient.PostAsJsonAsync("/api/v1/credit-cards", createPayload);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createBody = await createResponse.Content.ReadFromJsonAsync<CreateCardResponse>();
        createBody.Should().NotBeNull();
        Guid cardId = createBody!.Id;

        var getResponse = await HttpClient.GetAsync($"/api/v1/credit-cards/{cardId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var card = await getResponse.Content.ReadFromJsonAsync<CardResponse>();
        card.Should().NotBeNull();
        card!.Id.Should().Be(cardId);
        card.Name.Should().Be("Cartão Nubank");
        card.Color.Should().Be("#820AD1");
        card.Last4.Should().Be("1234");
        card.Network.Should().Be("Visa");
        card.CurrencyCode.Should().Be("BRL");
        card.BankId.Should().Be(bankId);
        card.PaymentAccountId.Should().Be(paymentAccountId);
        card.ClosingDay.Should().Be(15);
        card.DueDay.Should().Be(20);
    }

    private sealed record BankInfo(Guid Id, string Code, string? Name);

    private sealed record CreateCardResponse(Guid Id);

    private sealed record CardResponse(
        Guid Id,
        Guid LedgerId,
        string Name,
        int ClosingDay,
        int DueDay,
        Guid PaymentAccountId,
        decimal? CreditLimit,
        string? Color,
        string? Last4,
        string? Network,
        string CurrencyCode,
        Guid? BankId,
        DateTime CreatedAtUtc);
}

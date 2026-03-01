using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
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

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task CreateParceledCharge_CreatesInstallmentsAcrossStatements()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Parceled Test");
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var createCardPayload = new
        {
            LedgerId = ledgerId,
            Name = "Cartão Parcelado",
            ClosingDay = 15,
            DueDay = 20,
            PaymentAccountId = paymentAccountId,
        };

        var createCardResponse = await HttpClient.PostAsJsonAsync("/api/v1/credit-cards", createCardPayload);
        createCardResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var cardBody = await createCardResponse.Content.ReadFromJsonAsync<CreateCardResponse>();
        Guid cardId = cardBody!.Id;

        var parceledPayload = new
        {
            TotalAmount = -300m,
            InstallmentCount = 3,
            Description = "Compra parcelada em 3x",
            FirstOccurredAtUtc = new DateTime(2026, 2, 10, 12, 0, 0, DateTimeKind.Utc),
        };

        var parceledResponse = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/charges/parceled", parceledPayload);
        parceledResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var parceledBody = await parceledResponse.Content.ReadFromJsonAsync<ParceledChargeResponse>(JsonOptions);
        parceledBody.Should().NotBeNull();
        parceledBody!.ChargeIds.Should().HaveCount(3);
        parceledBody.InstallmentGroupId.Should().NotBeEmpty();

        var statementsResponse = await HttpClient.GetAsync($"/api/v1/credit-cards/{cardId}/statements");
        statementsResponse.EnsureSuccessStatusCode();
        var statements = await statementsResponse.Content.ReadFromJsonAsync<StatementWithChargesDto[]>(JsonOptions);
        statements.Should().NotBeNull();
        statements!.Length.Should().BeGreaterOrEqualTo(3);

        var allCharges = statements.SelectMany(s => s.Charges).ToList();
        var parceledCharges = allCharges.Where(c => parceledBody.ChargeIds.Contains(c.Id)).OrderBy(c => c.InstallmentIndex).ToList();
        parceledCharges.Should().HaveCount(3);
        parceledCharges[0].Amount.Should().Be(-100m);
        parceledCharges[1].Amount.Should().Be(-100m);
        parceledCharges[2].Amount.Should().Be(-100m);
        parceledCharges[0].InstallmentIndex.Should().Be(1);
        parceledCharges[1].InstallmentIndex.Should().Be(2);
        parceledCharges[2].InstallmentIndex.Should().Be(3);
        parceledCharges.All(c => c.InstallmentGroupId == parceledBody.InstallmentGroupId).Should().BeTrue();
    }

    private sealed record BankInfo(Guid Id, string Code, string? Name);

    private sealed record ParceledChargeResponse(Guid InstallmentGroupId, Guid[] ChargeIds);

    private sealed record StatementWithChargesDto(Guid Id, IReadOnlyList<StatementChargeDto> Charges);

    private sealed record StatementChargeDto(Guid Id, decimal Amount, int? InstallmentIndex, Guid? InstallmentGroupId);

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

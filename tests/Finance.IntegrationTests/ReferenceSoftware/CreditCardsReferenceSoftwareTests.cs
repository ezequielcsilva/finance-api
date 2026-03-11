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

        SetLedger(ledgerId);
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

        var createCardPayload = new
        {
            LedgerId = ledgerId,
            Name = "Cartão Parcelado",
            ClosingDay = 15,
            DueDay = 20,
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

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task DashboardTransactions_WithCreditCardId_ReturnsChargesNotCashTransactions()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Timeline CC Test");
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var createCardPayload = new
        {
            LedgerId = ledgerId,
            Name = "Cartão Timeline",
            ClosingDay = 13,
            DueDay = 20,
        };

        var createCardResponse = await HttpClient.PostAsJsonAsync("/api/v1/credit-cards", createCardPayload);
        createCardResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var cardBody = await createCardResponse.Content.ReadFromJsonAsync<CreateCardResponse>(JsonOptions);
        Guid cardId = cardBody!.Id;

        var chargePayload = new
        {
            Amount = -150m,
            Description = "Compra no cartão",
            OccurredAtUtc = new DateTime(2026, 2, 10, 14, 0, 0, DateTimeKind.Utc),
        };

        var chargeResponse = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/charges", chargePayload);
        chargeResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        await HttpClient.CreateTransactionAsync(accountId, -50m, "Transação em conta", new DateTime(2026, 2, 5, 12, 0, 0, DateTimeKind.Utc));

        var timelineResponse = await HttpClient.GetAsync(
            $"/api/v1/dashboard/transactions?creditCardId={cardId}&from=2026-01-14&to=2026-02-13&includePlanned=false");
        timelineResponse.EnsureSuccessStatusCode();

        var timelineBody = await timelineResponse.Content.ReadFromJsonAsync<TimelineResponse>(JsonOptions);
        timelineBody.Should().NotBeNull();
        timelineBody!.Items.Should().NotBeEmpty();

        var creditCardCharges = timelineBody.Items!.Where(i => i.Type == "CreditCardCharge").ToList();
        creditCardCharges.Should().ContainSingle(c => c.Amount == -150m && c.Description == "Compra no cartão");

        var cashActuals = timelineBody.Items!.Where(i => i.Type == "Actual").ToList();
        cashActuals.Should().BeEmpty();
    }

    private sealed record BankInfo(Guid Id, string Code, string? Name);

    private sealed record TimelineResponse(IReadOnlyList<TimelineItemDto>? Items, int TotalCount, int Page, int PageSize);

    private sealed record TimelineItemDto(string Type, Guid? Id, DateTime OccurredAtUtc, decimal Amount, string Description, Guid? AccountId, Guid? CreditCardId);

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
        decimal? CreditLimit,
        string? Color,
        string? Last4,
        string? Network,
        string CurrencyCode,
        Guid? BankId,
        DateTime CreatedAtUtc);
}

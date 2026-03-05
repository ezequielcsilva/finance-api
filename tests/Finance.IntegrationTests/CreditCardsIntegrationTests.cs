using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

[Collection("Integration")]
public sealed class CreditCardsIntegrationTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    [Trait("Category", "Integration")]
    public async Task PayCreditCard_AfterClosingDay_PaysOldestUnpaidStatement()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("CC Pay Test");
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var createCardPayload = new
        {
            LedgerId = ledgerId,
            Name = "Cartão Teste",
            ClosingDay = 15,
            DueDay = 20,
        };

        var createCardResponse = await HttpClient.PostAsJsonAsync("/api/v1/credit-cards", createCardPayload);
        createCardResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var cardBody = await createCardResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        Guid cardId = cardBody!.Id;

        var chargeAprilPayload = new
        {
            Amount = -100m,
            Description = "Parcela 1/2 (antes do fechamento)",
            OccurredAtUtc = new DateTime(2026, 4, 10, 12, 0, 0, DateTimeKind.Utc),
        };

        var chargeAprilResponse = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/charges", chargeAprilPayload);
        chargeAprilResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var chargeMayPayload = new
        {
            Amount = -200m,
            Description = "Compra após fechamento (próxima fatura)",
            OccurredAtUtc = new DateTime(2026, 4, 20, 12, 0, 0, DateTimeKind.Utc),
        };

        var chargeMayResponse = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/charges", chargeMayPayload);
        chargeMayResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var payPayload = new
        {
            PaymentAccountId = accountId,
            Amount = 100m,
            OccurredAtUtc = new DateTime(2026, 4, 22, 12, 0, 0, DateTimeKind.Utc),
            Description = "Pagamento fatura",
        };

        var payResponse = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/payments", payPayload);
        payResponse.StatusCode.Should().Be(HttpStatusCode.Accepted);

        await ProcessCashInboxAsync();

        var statementsResponse = await HttpClient.GetAsync($"/api/v1/credit-cards/{cardId}/statements");
        statementsResponse.EnsureSuccessStatusCode();
        var statements = await statementsResponse.Content.ReadFromJsonAsync<StatementDto[]>(JsonOptions);
        statements.Should().NotBeNull();

        var april = statements!.Single(s => s.Year == 2026 && s.Month == 4);
        april.TotalCharges.Should().Be(100m);
        april.TotalPayments.Should().Be(100m);
        april.Status.Should().Be("Paid");

        var may = statements!.Single(s => s.Year == 2026 && s.Month == 5);
        may.TotalCharges.Should().Be(200m);
        may.TotalPayments.Should().Be(0m);
        may.Status.Should().Be("Open");
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task PayCreditCard_PartialPayment_MarksOnlyCoveredChargesAsPaid()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("CC Partial Pay Test");
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var createCardPayload = new
        {
            LedgerId = ledgerId,
            Name = "Cartão Teste",
            ClosingDay = 15,
            DueDay = 20,
        };

        var createCardResponse = await HttpClient.PostAsJsonAsync("/api/v1/credit-cards", createCardPayload);
        createCardResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var cardBody = await createCardResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        Guid cardId = cardBody!.Id;

        var charge1Payload = new
        {
            Amount = -100m,
            Description = "Parcela 1/3",
            OccurredAtUtc = new DateTime(2026, 4, 10, 12, 0, 0, DateTimeKind.Utc),
            InstallmentGroupId = Guid.NewGuid(),
            InstallmentIndex = 1,
            InstallmentCount = 3,
        };

        var charge1Response = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/charges", charge1Payload);
        charge1Response.StatusCode.Should().Be(HttpStatusCode.Created);
        var charge1Body = await charge1Response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        Guid charge1Id = charge1Body!.Id;

        var charge2Payload = new
        {
            Amount = -200m,
            Description = "Outra despesa na fatura",
            OccurredAtUtc = new DateTime(2026, 4, 11, 12, 0, 0, DateTimeKind.Utc),
        };

        var charge2Response = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/charges", charge2Payload);
        charge2Response.StatusCode.Should().Be(HttpStatusCode.Created);
        var charge2Body = await charge2Response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        Guid charge2Id = charge2Body!.Id;

        var payPayload = new
        {
            PaymentAccountId = accountId,
            Amount = 100m,
            OccurredAtUtc = new DateTime(2026, 4, 12, 12, 0, 0, DateTimeKind.Utc),
            Description = "Pagamento parcial",
        };

        var payResponse = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/payments", payPayload);
        payResponse.StatusCode.Should().Be(HttpStatusCode.Accepted);

        await ProcessCashInboxAsync();

        var statementsResponse = await HttpClient.GetAsync($"/api/v1/credit-cards/{cardId}/statements");
        statementsResponse.EnsureSuccessStatusCode();
        var statements = await statementsResponse.Content.ReadFromJsonAsync<StatementWithChargesDto[]>(JsonOptions);
        statements.Should().NotBeNull();

        var april = statements!.Single(s => s.Year == 2026 && s.Month == 4);
        april.TotalCharges.Should().Be(300m);
        april.TotalPayments.Should().Be(100m);
        april.Status.Should().Be("Open");

        var c1 = april.Charges.Single(c => c.Id == charge1Id);
        c1.PaidAtUtc.Should().NotBeNull();

        var c2 = april.Charges.Single(c => c.Id == charge2Id);
        c2.PaidAtUtc.Should().BeNull();
    }

    private sealed record IdResponse(Guid Id);
    private sealed record StatementDto(int Year, int Month, string Status, decimal TotalCharges, decimal TotalPayments);

    private sealed record StatementWithChargesDto(
        int Year,
        int Month,
        string Status,
        decimal TotalCharges,
        decimal TotalPayments,
        IReadOnlyList<ChargeDto> Charges);

    private sealed record ChargeDto(Guid Id, DateTime? PaidAtUtc);
}


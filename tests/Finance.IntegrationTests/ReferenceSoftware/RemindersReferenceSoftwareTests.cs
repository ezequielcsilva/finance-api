using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests.ReferenceSoftware;

/// <summary>
/// Testes de integração para validar o checklist de maturidade 3.7: Reminders em transactions e charges.
/// </summary>
[Collection("Integration")]
public sealed class RemindersReferenceSoftwareTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task PostReminder_ForTransaction_GetList_Delete()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Reminders Transaction");
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid transactionId = await HttpClient.CreateTransactionAsync(accountId, -30m, "Transação com lembrete");

        DateTime remindAt = DateTime.UtcNow.AddDays(1);
        var createPayload = new
        {
            RemindAtUtc = remindAt,
            Message = "Revisar essa transação"
        };

        var createResponse = await HttpClient.PostAsJsonAsync(
            $"/api/v1/cash/transactions/{transactionId}/reminders",
            createPayload);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createBody = await createResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        createBody.Should().NotBeNull();
        Guid reminderId = createBody!.Id;

        var listResponse = await HttpClient.GetAsync($"/api/v1/cash/transactions/{transactionId}/reminders");
        listResponse.EnsureSuccessStatusCode();
        var reminders = await listResponse.Content.ReadFromJsonAsync<ReminderDto[]>(JsonOptions);
        reminders.Should().NotBeNull();
        reminders!.Length.Should().Be(1);
        reminders[0].Id.Should().Be(reminderId);
        reminders[0].Message.Should().Be("Revisar essa transação");
        reminders[0].Status.Should().Be("Pending");

        var deleteResponse = await HttpClient.DeleteAsync($"/api/v1/reminders/{reminderId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var listAfterResponse = await HttpClient.GetAsync($"/api/v1/cash/transactions/{transactionId}/reminders");
        listAfterResponse.EnsureSuccessStatusCode();
        var remindersAfter = await listAfterResponse.Content.ReadFromJsonAsync<ReminderDto[]>(JsonOptions);
        remindersAfter.Should().NotBeNull();
        remindersAfter!.Length.Should().Be(0);
    }

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task PostReminder_ForCharge_GetList_Delete()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Reminders Charge");
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var cardPayload = new
        {
            LedgerId = ledgerId,
            Name = "Cartão Lembretes",
            ClosingDay = 15,
            DueDay = 20,
            PaymentAccountId = paymentAccountId,
            Color = "#0F0",
            Last4 = "5678"
        };
        var cardResponse = await HttpClient.PostAsJsonAsync("/api/v1/credit-cards", cardPayload);
        cardResponse.EnsureSuccessStatusCode();
        var cardBody = await cardResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        Guid cardId = cardBody!.Id;

        var chargePayload = new
        {
            Amount = -120m,
            Description = "Compra parcelada",
            OccurredAtUtc = new DateTime(2026, 3, 8, 14, 0, 0, DateTimeKind.Utc)
        };
        var chargeResponse = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/charges", chargePayload);
        chargeResponse.EnsureSuccessStatusCode();
        var chargeBody = await chargeResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        Guid chargeId = chargeBody!.Id;

        DateTime remindAt = DateTime.UtcNow.AddDays(2);
        var createPayload = new
        {
            RemindAtUtc = remindAt,
            Message = "Pagar fatura antes do vencimento"
        };

        var createResponse = await HttpClient.PostAsJsonAsync(
            $"/api/v1/credit-cards/charges/{chargeId}/reminders",
            createPayload);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createBody = await createResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        createBody.Should().NotBeNull();
        Guid reminderId = createBody!.Id;

        var listResponse = await HttpClient.GetAsync($"/api/v1/credit-cards/charges/{chargeId}/reminders");
        listResponse.EnsureSuccessStatusCode();
        var reminders = await listResponse.Content.ReadFromJsonAsync<ReminderDto[]>(JsonOptions);
        reminders.Should().NotBeNull();
        reminders!.Length.Should().Be(1);
        reminders[0].Message.Should().Be("Pagar fatura antes do vencimento");

        var deleteResponse = await HttpClient.DeleteAsync($"/api/v1/reminders/{reminderId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    private sealed record IdResponse(Guid Id);

    private sealed record ReminderDto(Guid Id, DateTime RemindAtUtc, string Message, string Status, DateTime CreatedAtUtc, DateTime? TriggeredAtUtc);
}

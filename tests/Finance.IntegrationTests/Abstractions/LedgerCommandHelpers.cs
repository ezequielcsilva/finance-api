using System.Net.Http.Json;
using System.Text.Json;

namespace Finance.IntegrationTests.Abstractions;

/// <summary>
/// Helpers para setup de dados em testes de integração do Ledger (padrão Evently CommandHelpers).
/// </summary>
internal static class LedgerCommandHelpers
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    internal static async Task<Guid> CreateLedgerAsync(this HttpClient client, string name = "Pessoal")
    {
        var response = await client.PostAsJsonAsync("/api/v1/ledgers", new { Type = 1, Name = name });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    internal static async Task<Guid> CreateCheckingAccountAsync(this HttpClient client, Guid ledgerId)
    {
        var response = await client.PostAsJsonAsync("/api/v1/accounts", new
        {
            LedgerId = ledgerId,
            Name = "Conta corrente",
            AccountNumber = "123"
        });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    internal static async Task<Guid> CreateCreditCardAccountAsync(
        this HttpClient client,
        Guid ledgerId,
        Guid paymentAccountId,
        decimal creditLimit = 5000m)
    {
        var response = await client.PostAsJsonAsync("/api/v1/accounts/credit-card", new
        {
            LedgerId = ledgerId,
            Name = "Cartão",
            AccountNumber = "456",
            ClosingDay = 10,
            DueDay = 15,
            PaymentAccountId = paymentAccountId,
            CreditLimit = creditLimit
        });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    /// <param name="omitDates">When true, omits PurchaseDate and FirstInstallmentDate to test backend auto-fill (avoids -infinity).</param>
    internal static async Task<Guid> CreateInstallmentPlanAsync(
        this HttpClient client,
        Guid accountId,
        string? description = null,
        bool omitDates = false)
    {
        var payload = new Dictionary<string, object>
        {
            ["AccountId"] = accountId,
            ["Kind"] = 0,
            ["Description"] = description ?? "Compra teste integração",
            ["TotalAmount"] = 1200m,
            ["InstallmentCount"] = 3
        };
        if (!omitDates)
        {
            payload["PurchaseDate"] = new DateOnly(2026, 2, 26);
            payload["FirstInstallmentDate"] = new DateOnly(2026, 3, 15);
        }

        var response = await client.PostAsJsonAsync("/api/v1/installment-plans", payload);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    private sealed record IdResponse(Guid Id);
}

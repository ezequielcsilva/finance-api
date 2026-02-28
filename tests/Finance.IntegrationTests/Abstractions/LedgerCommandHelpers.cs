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
        var response = await client.PostAsJsonAsync("/api/v1/accounts", new
        {
            LedgerId = ledgerId,
            Name = "Cartão",
            AccountNumber = "456",
            AccountType = 1,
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
    /// <param name="installmentCount">1 para compra à vista no cartão, 2+ para parcelado. Default 3.</param>
    internal static async Task<Guid> CreateInstallmentPlanAsync(
        this HttpClient client,
        Guid accountId,
        string? description = null,
        bool omitDates = false,
        int installmentCount = 3,
        decimal totalAmount = 1200m)
    {
        var payload = new Dictionary<string, object>
        {
            ["AccountId"] = accountId,
            ["Kind"] = 0,
            ["Description"] = description ?? "Compra teste integração",
            ["TotalAmount"] = totalAmount,
            ["InstallmentCount"] = installmentCount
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

    internal static async Task<Guid> CreateBillAsync(
        this HttpClient client,
        Guid ledgerId,
        Guid paymentAccountId,
        string name,
        decimal amount,
        int dueDay = 15,
        bool isEssential = false)
    {
        var response = await client.PostAsJsonAsync("/api/v1/bills", new
        {
            LedgerId = ledgerId,
            Name = name,
            Amount = amount,
            DueDay = dueDay,
            Category = "Assinaturas",
            IsEssential = isEssential,
            PaymentAccountId = paymentAccountId
        });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    internal static async Task PayCreditCardAsync(
        this HttpClient client,
        Guid creditCardAccountId,
        decimal amount,
        DateTime? occurredAtUtc = null,
        DateOnly? statementDueDate = null)
    {
        object payload = statementDueDate.HasValue
            ? new
            {
                Amount = amount,
                OccurredAtUtc = occurredAtUtc ?? DateTime.UtcNow,
                StatementDueDate = statementDueDate.Value
            }
            : new
            {
                Amount = amount,
                OccurredAtUtc = occurredAtUtc ?? DateTime.UtcNow
            };

        var response = await client.PostAsJsonAsync(
            new Uri($"/api/v1/credit-cards/{creditCardAccountId}/payments", UriKind.Relative),
            payload);
        response.EnsureSuccessStatusCode();
    }

    internal static async Task<Guid> CreateGoalAsync(
        this HttpClient client,
        Guid ledgerId,
        string name = "Meta teste",
        decimal monthlyContribution = 500m,
        decimal? targetAmount = null,
        DateOnly? targetDate = null,
        bool isActive = true,
        Guid? reserveAccountId = null,
        int? dayOfMonth = null)
    {
        var payload = new
        {
            LedgerId = ledgerId,
            Name = name,
            MonthlyContribution = monthlyContribution,
            TargetAmount = targetAmount,
            TargetDate = targetDate,
            IsActive = isActive,
            ReserveAccountId = reserveAccountId,
            DayOfMonth = dayOfMonth
        };

        var response = await client.PostAsJsonAsync("/api/v1/goals", payload);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    internal static async Task<Guid> CreateTransactionAsync(
        this HttpClient client,
        Guid accountId,
        decimal amount,
        string description = "Transação teste",
        DateTime? occurredAtUtc = null,
        Guid? categoryId = null,
        Guid? costCenterId = null,
        string? tags = null)
    {
        var payload = new
        {
            AccountId = accountId,
            Amount = amount,
            Description = description,
            OccurredAtUtc = occurredAtUtc ?? DateTime.UtcNow,
            CategoryId = categoryId,
            CostCenterId = costCenterId,
            Tags = tags
        };

        var response = await client.PostAsJsonAsync("/api/v1/transactions", payload);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    private sealed record IdResponse(Guid Id);
}

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

[Collection("Integration")]
public sealed class LedgersIntegrationTests : IClassFixture<FinanceApiFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly FinanceApiFactory _factory;
    private readonly HttpClient _client;

    public LedgersIntegrationTests(FinanceApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Tenant-Id", FinanceApiFactory.TestTenantId.ToString());
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetLedgers_WhenAuthenticated_Returns200()
    {
        await _factory.SeedTestDataAsync();

        HttpResponseMessage response = await _client.GetAsync("/api/v1/ledgers");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetLedgers_WithoutTenantHeader_Returns403()
    {
        await _factory.SeedTestDataAsync();
        using HttpClient clientNoTenant = _factory.CreateClient();

        HttpResponseMessage response = await clientNoTenant.GetAsync("/api/v1/ledgers");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    /// <summary>
    /// Cobre a integração: criar plano via API → geração de planned transactions (via endpoint de reparo;
    /// em produção o outbox/Worker faz isso após o evento InstallmentPlanCreated).
    /// </summary>
    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateInstallmentPlan_OutboxProcessed_GeneratesPlannedTransactions()
    {
        await _factory.SeedTestDataAsync();

        Guid ledgerId = await CreateLedgerAsync();
        Guid paymentAccountId = await CreateCheckingAccountAsync(ledgerId);
        Guid creditCardAccountId = await CreateCreditCardAccountAsync(ledgerId, paymentAccountId);
        Guid planId = await CreateInstallmentPlanAsync(creditCardAccountId);

        // No TestServer o Quartz/IScheduler não está disponível; usamos o endpoint de geração
        // para exercitar a mesma lógica que o ProcessOutboxJob dispara (InstallmentPlanCreated → handler).
        var generateResponse = await _client.PostAsync(
            $"/api/v1/installment-plans/{planId}/generate-planned-transactions",
            null);
        if (!generateResponse.IsSuccessStatusCode)
        {
            string body = await generateResponse.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"generate-planned-transactions returned {(int)generateResponse.StatusCode}: {body}");
        }

        var planned = await _client.GetFromJsonAsync<List<PlannedTransactionDto>>(
            "/api/v1/planned-transactions?year=2026&month=3", JsonOptions);
        planned.Should().NotBeNull();
        var fromPlan = planned!.Where(p => p.SourceType == "InstallmentPlan" && p.SourceId == planId).ToList();
        fromPlan.Should().NotBeEmpty("planned transactions do plano devem existir após a geração");
        fromPlan.Should().Contain(p => p.Amount == -400m); // 1200/3, valor negativo (saída)
    }

    private async Task<Guid> CreateLedgerAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/ledgers", new { Type = 1, Name = "Pessoal" });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    private async Task<Guid> CreateCheckingAccountAsync(Guid ledgerId)
    {
        var response = await _client.PostAsJsonAsync("/api/v1/accounts", new
        {
            LedgerId = ledgerId,
            Name = "Conta corrente",
            AccountNumber = "123"
        });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    private async Task<Guid> CreateCreditCardAccountAsync(Guid ledgerId, Guid paymentAccountId)
    {
        var response = await _client.PostAsJsonAsync("/api/v1/accounts/credit-card", new
        {
            LedgerId = ledgerId,
            Name = "Cartão",
            AccountNumber = "456",
            ClosingDay = 10,
            DueDay = 15,
            PaymentAccountId = paymentAccountId,
            CreditLimit = 5000m
        });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    private async Task<Guid> CreateInstallmentPlanAsync(Guid accountId)
    {
        var response = await _client.PostAsJsonAsync("/api/v1/installment-plans", new
        {
            AccountId = accountId,
            Kind = 0,
            Description = "Compra teste integração",
            TotalAmount = 1200m,
            InstallmentCount = 3,
            PurchaseDate = new DateOnly(2026, 2, 26),
            FirstInstallmentDate = new DateOnly(2026, 3, 15)
        });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    private sealed record IdResponse(Guid Id);

    private sealed record PlannedTransactionDto(
        Guid Id,
        Guid LedgerId,
        decimal Amount,
        DateOnly PlannedDate,
        string SourceType,
        Guid? SourceId,
        string Status);
}

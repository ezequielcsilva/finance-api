using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Testes de integração do módulo Ledgers. Padrão Evently: BaseIntegrationTest, CommandHelpers.
/// </summary>
public sealed class LedgersIntegrationTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetLedgers_WhenAuthenticated_Returns200()
    {
        await Factory.SeedTestDataAsync();

        HttpResponseMessage response = await HttpClient.GetAsync("/api/v1/ledgers");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetLedgers_WithoutTenantHeader_Returns403()
    {
        await Factory.SeedTestDataAsync();
        using HttpClient clientNoTenant = Factory.CreateClient();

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
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid creditCardAccountId = await HttpClient.CreateCreditCardAccountAsync(ledgerId, paymentAccountId);
        Guid planId = await HttpClient.CreateInstallmentPlanAsync(creditCardAccountId);

        // No TestServer o Quartz não está disponível; usamos o endpoint de geração
        // para exercitar a mesma lógica que o ProcessOutboxJob dispara (InstallmentPlanCreated → handler).
        var generateResponse = await HttpClient.PostAsync(
            $"/api/v1/installment-plans/{planId}/generate-planned-transactions",
            null);
        if (!generateResponse.IsSuccessStatusCode)
        {
            string body = await generateResponse.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"generate-planned-transactions returned {(int)generateResponse.StatusCode}: {body}");
        }

        var planned = await HttpClient.GetFromJsonAsync<List<PlannedTransactionDto>>(
            "/api/v1/planned-transactions?year=2026&month=3", JsonOptions);
        planned.Should().NotBeNull();
        var fromPlan = planned!.Where(p => p.SourceType == "InstallmentPlan" && p.SourceId == planId).ToList();
        fromPlan.Should().NotBeEmpty("planned transactions do plano devem existir após a geração");
        fromPlan.Should().Contain(p => p.Amount == -400m); // 1200/3, valor negativo (saída)
    }

    /// <summary>
    /// Garante que criar plano sem PurchaseDate/FirstInstallmentDate não grava -infinity no banco.
    /// O backend preenche automaticamente (PurchaseDate=today, FirstInstallmentDate calculado para cartão).
    /// </summary>
    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateInstallmentPlan_WithoutDates_AutoFillsAndDoesNotStoreInfinity()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid creditCardAccountId = await HttpClient.CreateCreditCardAccountAsync(ledgerId, paymentAccountId);
        Guid planId = await HttpClient.CreateInstallmentPlanAsync(creditCardAccountId, "Compra sem datas explícitas", omitDates: true);

        var plans = await HttpClient.GetFromJsonAsync<List<InstallmentPlanDto>>("/api/v1/installment-plans", JsonOptions);
        plans.Should().NotBeNull();
        var plan = plans!.FirstOrDefault(p => p.Id == planId);
        plan.Should().NotBeNull("plano deve existir após criação");
        plan!.PurchaseDate.Should().NotBe(default, "PurchaseDate deve ser preenchida automaticamente (não 0001-01-01)");
        plan.FirstInstallmentDate.Should().NotBe(default, "FirstInstallmentDate deve ser calculada (não 0001-01-01)");
        plan.FirstInstallmentDate.Should().BeOnOrAfter(plan.PurchaseDate, "primeira cobrança deve ser >= data da compra");
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task UpdateInstallmentPlan_WithValidPayload_Returns204AndUpdatesPlan()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid creditCardAccountId = await HttpClient.CreateCreditCardAccountAsync(ledgerId, paymentAccountId);
        Guid planId = await HttpClient.CreateInstallmentPlanAsync(creditCardAccountId);

        var patchPayload = new
        {
            Description = "Compra atualizada via PATCH",
            TotalAmount = 2400m,
            InstallmentCount = 6
        };

        var patchResponse = await HttpClient.PatchAsJsonAsync(
            $"/api/v1/installment-plans/{planId}",
            patchPayload);

        patchResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var plans = await HttpClient.GetFromJsonAsync<List<InstallmentPlanDto>>("/api/v1/installment-plans", JsonOptions);
        plans.Should().NotBeNull();
        var updatedPlan = plans!.FirstOrDefault(p => p.Id == planId);
        updatedPlan.Should().NotBeNull();
        updatedPlan!.Description.Should().Be("Compra atualizada via PATCH");
        updatedPlan.TotalAmount.Should().Be(2400m);
        updatedPlan.InstallmentCount.Should().Be(6);
    }

    private sealed record InstallmentPlanDto(
        Guid Id,
        Guid LedgerId,
        Guid AccountId,
        int Kind,
        string Description,
        Guid? CategoryId,
        decimal TotalAmount,
        int InstallmentCount,
        DateOnly PurchaseDate,
        DateOnly FirstInstallmentDate,
        DateTime CreatedAtUtc,
        decimal TotalSettledAmount,
        decimal RemainingBalance,
        int SettledInstallmentCount);

    private sealed record PlannedTransactionDto(
        Guid Id,
        Guid LedgerId,
        decimal Amount,
        DateOnly PlannedDate,
        string SourceType,
        Guid? SourceId,
        string Status,
        string? Description,
        Guid? AccountId,
        string? AccountName,
        Guid? CategoryId,
        string? CategoryName);
}

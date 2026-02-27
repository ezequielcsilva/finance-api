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

    private sealed record PlannedTransactionDto(
        Guid Id,
        Guid LedgerId,
        decimal Amount,
        DateOnly PlannedDate,
        string SourceType,
        Guid? SourceId,
        string Status);
}

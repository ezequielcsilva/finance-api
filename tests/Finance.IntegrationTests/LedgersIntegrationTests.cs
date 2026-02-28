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

        HttpResponseMessage response = await HttpClient.GetAsync(new Uri("/api/v1/ledgers", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetLedgers_WithoutTenantHeader_Returns403()
    {
        await Factory.SeedTestDataAsync();
        using HttpClient clientNoTenant = Factory.CreateClient();

        HttpResponseMessage response = await clientNoTenant.GetAsync(new Uri("/api/v1/ledgers", UriKind.Relative));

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
            new Uri($"/api/v1/installment-plans/{planId}/generate-planned-transactions", UriKind.Relative),
            null);
        if (!generateResponse.IsSuccessStatusCode)
        {
            string body = await generateResponse.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"generate-planned-transactions returned {(int)generateResponse.StatusCode}: {body}");
        }

        var planned = await HttpClient.GetFromJsonAsync<List<PlannedTransactionDto>>(
            "/api/v1/planned-transactions?from=2026-03-01&to=2026-03-31", JsonOptions);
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

    /// <summary>
    /// Compra à vista no cartão (InstallmentCount=1) vira planned; ao pagar a fatura, autopost cria
    /// a transação real e marca planned como Posted — sem ação manual.
    /// </summary>
    [Fact]
    [Trait("Category", "Integration")]
    public async Task PayCreditCard_AutoPostsPlannedInstallmentsForStatement()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid creditCardAccountId = await HttpClient.CreateCreditCardAccountAsync(ledgerId, paymentAccountId);

        // Compra à vista: 1 parcela de 800, vence na fatura 15/mar
        Guid planId = await HttpClient.CreateInstallmentPlanAsync(
            creditCardAccountId,
            "Compra à vista no cartão",
            omitDates: false,
            installmentCount: 1,
            totalAmount: 800m);

        await HttpClient.PostAsync(
            new Uri($"/api/v1/installment-plans/{planId}/generate-planned-transactions", UriKind.Relative),
            null);

        var plannedBefore = await HttpClient.GetFromJsonAsync<List<PlannedTransactionDto>>(
            "/api/v1/planned-transactions?from=2026-03-01&to=2026-03-31", JsonOptions);
        var fromPlan = plannedBefore!
            .Where(p => p.SourceType == "InstallmentPlan" && p.SourceId == planId)
            .ToList();
        fromPlan.Should().ContainSingle().Which.Status.Should().Be("Planned");

        var dueDate = new DateOnly(2026, 3, 15);
        await HttpClient.PayCreditCardAsync(
            creditCardAccountId,
            amount: 800m,
            occurredAtUtc: new DateTime(2026, 3, 18, 12, 0, 0, DateTimeKind.Utc),
            statementDueDate: dueDate);

        var plannedAfter = await HttpClient.GetFromJsonAsync<List<PlannedTransactionDto>>(
            "/api/v1/planned-transactions?from=2026-03-01&to=2026-03-31", JsonOptions);
        var fromPlanAfter = plannedAfter!
            .Where(p => p.SourceType == "InstallmentPlan" && p.SourceId == planId)
            .ToList();
        fromPlanAfter.Should().ContainSingle().Which.Status.Should().Be("Posted");

        var transactionsResponse = await HttpClient.GetFromJsonAsync<GetAccountTransactionsResponse>(
            $"/api/v1/accounts/{creditCardAccountId}/transactions?from=2026-03-01&to=2026-03-31",
            JsonOptions);
        transactionsResponse.Should().NotBeNull();
        transactionsResponse!.Items.Should().Contain(t =>
            t.Description.Contains("Compra à vista") || t.Amount == -800m);
    }

    private sealed record GetAccountTransactionsResponse(
        List<TransactionItemDto> Items,
        int TotalCount,
        int Page,
        int PageSize);

    private sealed record TransactionItemDto(
        Guid Id,
        decimal Amount,
        string Description,
        DateTime OccurredAtUtc,
        Guid? CategoryId,
        Guid? TransferGroupId,
        string? TransferKind);

    private sealed record AccountWithBalanceDto(
        Guid Id,
        int AccountType,
        decimal Balance,
        decimal? CurrentBill,
        DateOnly? CurrentBillDueDate,
        decimal? CreditLimit,
        decimal? CommittedLimit,
        decimal? AvailableLimit);

    /// <summary>
    /// Bill (assinatura recorrente) no cartão: gera planned; currentBill e limite devem refletir o compromisso.
    /// </summary>
    [Fact]
    [Trait("Category", "Integration")]
    public async Task BillOnCreditCard_AppearsInCurrentBillAndImpactsLimit()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid creditCardAccountId = await HttpClient.CreateCreditCardAccountAsync(ledgerId, paymentAccountId, creditLimit: 5000m);

        _ = await HttpClient.CreateBillAsync(
            ledgerId,
            paymentAccountId: creditCardAccountId,
            name: "Streaming mensal",
            amount: 55m,
            dueDay: 15);

        var utc = DateTime.UtcNow;
        int y = utc.Year;
        int m = utc.Month;
        for (int i = 0; i < 3; i++)
        {
            int ym = m + i;
            int yy = y;
            if (ym > 12)
            {
                ym -= 12;
                yy++;
            }
            await HttpClient.PostAsync(
                new Uri($"/api/v1/planned-transactions/generate-month?year={yy}&month={ym}", UriKind.Relative),
                null);
        }

        var accounts = await HttpClient.GetFromJsonAsync<List<AccountWithBalanceDto>>(
            "/api/v1/accounts",
            JsonOptions);
        accounts.Should().NotBeNull();
        var card = accounts!.FirstOrDefault(a => a.Id == creditCardAccountId);
        card.Should().NotBeNull("cartão deve existir");
        card!.CurrentBill.Should().BeGreaterThan(0, "fatura atual deve incluir Bill planejada no ciclo");
        card.CurrentBill.Should().BeGreaterOrEqualTo(55m, "fatura deve incluir pelo menos o valor da Bill (55)");
        card.CommittedLimit.Should().BeGreaterThan(0);
        card.AvailableLimit.Should().BeLessThan(card.CreditLimit ?? 5000m);
    }
}

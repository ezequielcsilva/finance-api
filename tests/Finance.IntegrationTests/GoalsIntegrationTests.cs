using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Testes de integração do GET /goals com currentAmount (saldo da conta reserva).
/// </summary>
public sealed class GoalsIntegrationTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetGoals_WithoutReserveAccountId_ReturnsCurrentAmountZero()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid goalId = await HttpClient.CreateGoalAsync(ledgerId, "Meta sem reserva", reserveAccountId: null);

        var response = await HttpClient.GetFromJsonAsync<GetGoalsResponseDto>("/api/v1/goals", JsonOptions);
        response.Should().NotBeNull();
        var goal = response!.Goals.FirstOrDefault(g => g.Id == goalId);
        goal.Should().NotBeNull("meta deve existir após criação");
        goal!.ReserveAccountId.Should().BeNull();
        goal.CurrentAmount.Should().Be(0m, "sem reserveAccountId, currentAmount deve ser 0");
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetGoals_WithReserveAccountAndTransaction_ReturnsCurrentAmountAsBalance()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid reserveAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        await HttpClient.CreateTransactionAsync(
            reserveAccountId,
            amount: 1500m,
            description: "Aporte meta",
            occurredAtUtc: new DateTime(2026, 2, 15, 12, 0, 0, DateTimeKind.Utc));

        Guid goalId = await HttpClient.CreateGoalAsync(
            ledgerId,
            "Meta com cofrinho",
            reserveAccountId: reserveAccountId);

        var response = await HttpClient.GetFromJsonAsync<GetGoalsResponseDto>("/api/v1/goals", JsonOptions);
        response.Should().NotBeNull();
        var goal = response!.Goals.FirstOrDefault(g => g.Id == goalId);
        goal.Should().NotBeNull("meta deve existir após criação");
        goal!.ReserveAccountId.Should().Be(reserveAccountId);
        goal.CurrentAmount.Should().Be(1500m, "currentAmount = saldo da conta reserva (soma das transações)");
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetGoals_ReserveAccountFromOtherLedger_ReturnsCurrentAmountZero()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerA = await HttpClient.CreateLedgerAsync("Ledger A");
        Guid ledgerB = await HttpClient.CreateLedgerAsync("Ledger B");
        Guid accountInB = await HttpClient.CreateCheckingAccountAsync(ledgerB);
        await HttpClient.CreateTransactionAsync(
            accountInB,
            amount: 2000m,
            description: "Saldo em B",
            occurredAtUtc: new DateTime(2026, 2, 10, 10, 0, 0, DateTimeKind.Utc));

        Guid goalId = await HttpClient.CreateGoalAsync(
            ledgerA,
            "Meta em A com reserva de B",
            reserveAccountId: accountInB);

        var response = await HttpClient.GetFromJsonAsync<GetGoalsResponseDto>("/api/v1/goals", JsonOptions);
        response.Should().NotBeNull();
        var goal = response!.Goals.FirstOrDefault(g => g.Id == goalId);
        goal.Should().NotBeNull("meta deve existir após criação");
        goal!.ReserveAccountId.Should().Be(accountInB);
        goal.CurrentAmount.Should().Be(0m, "conta reserva pertence a outro ledger: isolamento retorna 0");
    }

    private sealed record GetGoalsResponseDto(IReadOnlyList<GoalDto> Goals);

    private sealed record GoalDto(
        Guid Id,
        Guid LedgerId,
        string Name,
        decimal MonthlyContribution,
        decimal? TargetAmount,
        DateOnly? TargetDate,
        bool IsActive,
        Guid? ReserveAccountId,
        int? DayOfMonth,
        decimal CurrentAmount);
}

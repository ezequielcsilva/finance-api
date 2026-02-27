using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Testes de integração do POST /goals/{goalId}/reserve-transfers (aporte em meta).
/// </summary>
public sealed class GoalReserveTransfersIntegrationTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private static readonly DateTime OccurredAt = new DateTime(2026, 2, 27, 12, 0, 0, DateTimeKind.Utc);
    private const decimal TransferAmount = 500m;

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateReserveTransfer_WhenGoalHasNoReserveAccount_Returns400()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid fromAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid goalId = await HttpClient.CreateGoalAsync(ledgerId, "Meta sem reserva", reserveAccountId: null);

        var payload = new
        {
            FromAccountId = fromAccountId,
            Amount = TransferAmount,
            OccurredAtUtc = OccurredAt,
            Description = "Aporte teste"
        };

        var response = await HttpClient.PostAsJsonAsync(
            $"/api/v1/goals/{goalId}/reserve-transfers",
            payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest, "meta sem reserveAccountId deve retornar 400");
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreateReserveTransfer_WithValidPayload_CreatesTwoTransactionsAndUpdatesBalances()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid fromAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid reserveAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid goalId = await HttpClient.CreateGoalAsync(
            ledgerId,
            "Meta com cofrinho",
            reserveAccountId: reserveAccountId);

        await HttpClient.CreateTransactionAsync(
            fromAccountId,
            amount: 2000m,
            description: "Saldo inicial",
            occurredAtUtc: OccurredAt.AddDays(-1));

        var accountsBefore = await HttpClient.GetFromJsonAsync<List<AccountBalanceDto>>(
            $"/api/v1/accounts?ledgerId={ledgerId}", JsonOptions);
        accountsBefore.Should().NotBeNull().And.NotBeEmpty();
        var accountsBeforeList = accountsBefore!;
        var fromBefore = accountsBeforeList.First(a => a.Id == fromAccountId);
        var reserveBefore = accountsBeforeList.First(a => a.Id == reserveAccountId);
        decimal fromBalanceBefore = fromBefore.Balance;
        decimal reserveBalanceBefore = reserveBefore.Balance;

        var payload = new
        {
            FromAccountId = fromAccountId,
            Amount = TransferAmount,
            OccurredAtUtc = OccurredAt,
            Description = "Aporte meta: Fundo de emergência"
        };

        var response = await HttpClient.PostAsJsonAsync(
            $"/api/v1/goals/{goalId}/reserve-transfers",
            payload);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<CreateReserveTransferResponseDto>(JsonOptions);
        body.Should().NotBeNull();
        body!.TransferGroupId.Should().NotBeEmpty();
        body.FromTransactionId.Should().NotBeEmpty();
        body.ToTransactionId.Should().NotBeEmpty();
        body.FromTransactionId.Should().NotBe(body.ToTransactionId);

        var fromTransactions = await HttpClient.GetFromJsonAsync<GetAccountTransactionsResponseDto>(
            $"/api/v1/accounts/{fromAccountId}/transactions?from=2026-02-01&to=2026-02-28",
            JsonOptions);
        fromTransactions.Should().NotBeNull();
        var debitTx = fromTransactions!.Items.FirstOrDefault(t =>
            t.TransferGroupId == body.TransferGroupId && t.TransferKind == "GoalReserve");
        debitTx.Should().NotBeNull("transação de saída deve existir na conta origem");
        debitTx!.Amount.Should().Be(-TransferAmount);
        debitTx.CategoryId.Should().BeNull();

        var reserveTransactions = await HttpClient.GetFromJsonAsync<GetAccountTransactionsResponseDto>(
            $"/api/v1/accounts/{reserveAccountId}/transactions?from=2026-02-01&to=2026-02-28",
            JsonOptions);
        reserveTransactions.Should().NotBeNull();
        var creditTx = reserveTransactions!.Items.FirstOrDefault(t =>
            t.TransferGroupId == body.TransferGroupId && t.TransferKind == "GoalReserve");
        creditTx.Should().NotBeNull("transação de entrada deve existir na conta reserva");
        creditTx!.Amount.Should().Be(TransferAmount);
        creditTx.CategoryId.Should().BeNull();

        var accountsAfter = await HttpClient.GetFromJsonAsync<List<AccountBalanceDto>>(
            $"/api/v1/accounts?ledgerId={ledgerId}", JsonOptions);
        accountsAfter.Should().NotBeNull().And.NotBeEmpty();
        var accountsAfterList = accountsAfter!;
        var fromAfter = accountsAfterList.First(a => a.Id == fromAccountId);
        var reserveAfter = accountsAfterList.First(a => a.Id == reserveAccountId);

        fromAfter.Balance.Should().Be(fromBalanceBefore - TransferAmount, "conta origem deve diminuir");
        reserveAfter.Balance.Should().Be(reserveBalanceBefore + TransferAmount, "conta reserva deve aumentar");
        (fromAfter.Balance + reserveAfter.Balance).Should().Be(
            fromBalanceBefore + reserveBalanceBefore,
            "transferência interna: soma dos saldos deve permanecer constante");
    }

    private sealed record CreateReserveTransferResponseDto(
        Guid TransferGroupId,
        Guid FromTransactionId,
        Guid ToTransactionId);

    private sealed record AccountBalanceDto(Guid Id, decimal Balance);

    private sealed record GetAccountTransactionsResponseDto(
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
}

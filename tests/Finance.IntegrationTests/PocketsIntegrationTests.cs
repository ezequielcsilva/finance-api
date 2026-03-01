using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Testes de integração do módulo Pockets.
/// Pocket só via POST /pockets (regra do plano).
/// Deposit/Withdraw: validam end-to-end com ProcessCashInboxAsync (Opção 1).
/// </summary>
[Collection("Integration")]
public sealed class PocketsIntegrationTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetPockets_WhenAuthenticated_Returns200()
    {
        await Factory.SeedTestDataAsync();

        var response = await HttpClient.GetAsync("/api/v1/pockets");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreatePocket_WithValidPayload_Returns201()
    {
        await Factory.SeedTestDataAsync();
        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var response = await HttpClient.PostAsJsonAsync("/api/v1/pockets", new
        {
            LedgerId = ledgerId,
            FundingAccountId = accountId,
            Name = "Pocket teste"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task DepositPocket_Returns202Accepted_AndTransferCreatedEndToEnd()
    {
        await Factory.SeedTestDataAsync();
        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid fundingAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        var createResponse = await HttpClient.PostAsJsonAsync("/api/v1/pockets", new
        {
            LedgerId = ledgerId,
            FundingAccountId = fundingAccountId,
            Name = "Pocket para deposit"
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<CreatedPocketResponse>(JsonOptions);
        created.Should().NotBeNull();

        using var depositRequest = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/pockets/{created!.pocketId}/deposit");
        depositRequest.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        depositRequest.Content = JsonContent.Create(new { Amount = 100m, OccurredAtUtc = DateTime.UtcNow, Description = "Depósito teste" });
        var response = await HttpClient.SendAsync(depositRequest);

        response.StatusCode.Should().Be(HttpStatusCode.Accepted);

        await ProcessCashInboxAsync();

        var accounts = await HttpClient.GetFromJsonAsync<List<AccountBalanceDto>>(
            $"/api/v1/cash/accounts?ledgerId={ledgerId}&includePockets=true", JsonOptions);
        accounts.Should().NotBeNull().And.NotBeEmpty();
        var pocketAccount = accounts!.FirstOrDefault(a => a.Id == created.accountId);
        pocketAccount.Should().NotBeNull("pocket account should exist");
        pocketAccount!.Balance.Should().Be(100m, "deposit of 100 should credit pocket account");
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task WithdrawPocket_Returns202Accepted_AndTransferCreatedEndToEnd()
    {
        await Factory.SeedTestDataAsync();
        Guid ledgerId = await HttpClient.CreateLedgerAsync();
        Guid fundingAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        var createResponse = await HttpClient.PostAsJsonAsync("/api/v1/pockets", new
        {
            LedgerId = ledgerId,
            FundingAccountId = fundingAccountId,
            Name = "Pocket para withdraw"
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<CreatedPocketResponse>(JsonOptions);
        created.Should().NotBeNull();

        using var depositRequest = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/pockets/{created!.pocketId}/deposit");
        depositRequest.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        depositRequest.Content = JsonContent.Create(new { Amount = 100m, OccurredAtUtc = DateTime.UtcNow, Description = "Saldo inicial" });
        var depositResponse = await HttpClient.SendAsync(depositRequest);
        depositResponse.StatusCode.Should().Be(HttpStatusCode.Accepted);

        await ProcessCashInboxAsync();

        using var withdrawRequest = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/pockets/{created!.pocketId}/withdraw");
        withdrawRequest.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        withdrawRequest.Content = JsonContent.Create(new { Amount = 50m, OccurredAtUtc = DateTime.UtcNow, Description = "Saque teste" });
        var response = await HttpClient.SendAsync(withdrawRequest);

        response.StatusCode.Should().Be(HttpStatusCode.Accepted);

        await ProcessCashInboxAsync();

        var accounts = await HttpClient.GetFromJsonAsync<List<AccountBalanceDto>>(
            $"/api/v1/cash/accounts?ledgerId={ledgerId}&includePockets=true", JsonOptions);
        accounts.Should().NotBeNull().And.NotBeEmpty();
        var pocketAccount = accounts!.FirstOrDefault(a => a.Id == created.accountId);
        pocketAccount.Should().NotBeNull("pocket account should exist");
        pocketAccount!.Balance.Should().Be(50m, "deposit 100 then withdraw 50 = 50");
    }

    private sealed record CreatedPocketResponse(Guid pocketId, Guid accountId);

    private sealed record AccountBalanceDto(Guid Id, decimal Balance);
}

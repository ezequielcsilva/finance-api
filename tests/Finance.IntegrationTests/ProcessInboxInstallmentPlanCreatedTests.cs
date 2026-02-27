using System.Data.Common;
using System.Net.Http.Json;
using System.Text.Json;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Common.Infrastructure.Serialization;
using Finance.IntegrationTests.Abstractions;
using Finance.Modules.Ledgers.Infrastructure.Inbox;
using Finance.Modules.Ledgers.IntegrationEvents;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using NSubstitute;
using Quartz;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Testes de integração para identificar por que TenantId e InstallmentPlanId chegam como Guid.Empty
/// ao processar InstallmentPlanCreatedIntegrationEvent no ProcessInboxJob.
/// Segue o padrão Evently: BaseIntegrationTest, CleanLedgerInboxOutboxAsync, CommandHelpers.
/// </summary>
public sealed class ProcessInboxInstallmentPlanCreatedTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions SystemTextJsonOptions = new() { PropertyNameCaseInsensitive = true };

    /// <summary>
    /// Cenário 1: JSON com propriedades corretas (PascalCase, como SerializerSettings grava) - deve funcionar.
    /// </summary>
    [Fact]
    [Trait("Category", "Integration")]
    public async Task ProcessInbox_WithCorrectJson_GeneratesPlannedTransactions()
    {
        await Factory.SeedTestDataAsync();
        await CleanLedgerInboxOutboxAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Pessoal Inbox Test");
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid creditCardAccountId = await HttpClient.CreateCreditCardAccountAsync(ledgerId, paymentAccountId);
        Guid planId = await HttpClient.CreateInstallmentPlanAsync(creditCardAccountId, "Compra teste ProcessInbox");

        var integrationEvent = new InstallmentPlanCreatedIntegrationEvent(
            FinanceApiFactory.TestTenantId,
            planId);

        string contentJson = JsonConvert.SerializeObject(integrationEvent, SerializerSettings.Instance);
        await InsertInboxMessageAsync(Guid.NewGuid(), "InstallmentPlanCreatedIntegrationEvent", contentJson);

        await ExecuteProcessInboxJobAsync();

        var planned = await HttpClient.GetFromJsonAsync<List<PlannedTransactionDto>>(
            "/api/v1/planned-transactions?year=2026&month=3", SystemTextJsonOptions);
        planned.Should().NotBeNull();
        var fromPlan = planned!.Where(p => p.SourceType == "InstallmentPlan" && p.SourceId == planId).ToList();
        fromPlan.Should().NotBeEmpty("deve gerar planned transactions quando o JSON está correto");
    }

    /// <summary>
    /// Cenário 2: JSON SEM TenantId e InstallmentPlanId - com [JsonProperty(Required.Always)]
    /// a deserialização falha com JsonSerializationException (não mais Guid.Empty silencioso).
    /// </summary>
    [Fact]
    [Trait("Category", "Integration")]
    public async Task ProcessInbox_WhenJsonMissingTenantIdAndInstallmentPlanId_FailsWithJsonSerializationException()
    {
        await Factory.SeedTestDataAsync();
        await CleanLedgerInboxOutboxAsync();

        Guid eventId = Guid.NewGuid();
        string contentJson = $$"""
            {
                "$type": "Finance.Modules.Ledgers.IntegrationEvents.InstallmentPlanCreatedIntegrationEvent, Finance.Modules.Ledgers.IntegrationEvents",
                "Id": "{{eventId}}",
                "OccurredOnUtc": "2026-02-26T12:00:00Z"
            }
            """;

        Guid inboxMessageId = Guid.NewGuid();
        await InsertInboxMessageAsync(inboxMessageId, "InstallmentPlanCreatedIntegrationEvent", contentJson);

        await ExecuteProcessInboxJobAsync();

        var (processedOnUtc, error) = await GetInboxMessageStatusAsync(inboxMessageId);
        processedOnUtc.Should().NotBeNull("a mensagem deve ter sido processada");
        error.Should().NotBeNullOrEmpty("Required.Always faz deserialização falhar quando propriedades faltam");
        error.Should().Contain("JsonSerializationException")
            .And.Contain("TenantId")
            .And.Contain("Required");
    }

    /// <summary>
    /// Cenário 3: JSON com camelCase (como System.Text.Json/MassTransit pode serializar).
    /// </summary>
    [Fact]
    [Trait("Category", "Integration")]
    public async Task ProcessInbox_WithCamelCaseJson_DeserializesCorrectly()
    {
        await Factory.SeedTestDataAsync();
        await CleanLedgerInboxOutboxAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Pessoal Inbox Test");
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid creditCardAccountId = await HttpClient.CreateCreditCardAccountAsync(ledgerId, paymentAccountId);
        Guid planId = await HttpClient.CreateInstallmentPlanAsync(creditCardAccountId);

        string contentJson = $$"""
            {
                "$type": "Finance.Modules.Ledgers.IntegrationEvents.InstallmentPlanCreatedIntegrationEvent, Finance.Modules.Ledgers.IntegrationEvents",
                "id": "11111111-1111-1111-1111-111111111111",
                "occurredOnUtc": "2026-02-26T12:00:00Z",
                "tenantId": "{{FinanceApiFactory.TestTenantId}}",
                "installmentPlanId": "{{planId}}"
            }
            """;

        await InsertInboxMessageAsync(Guid.NewGuid(), "InstallmentPlanCreatedIntegrationEvent", contentJson);

        await ExecuteProcessInboxJobAsync();

        var planned = await HttpClient.GetFromJsonAsync<List<PlannedTransactionDto>>(
            "/api/v1/planned-transactions?year=2026&month=3", SystemTextJsonOptions);
        planned.Should().NotBeNull();
        var fromPlan = planned!.Where(p => p.SourceType == "InstallmentPlan" && p.SourceId == planId).ToList();
        fromPlan.Should().NotBeEmpty("Newtonsoft com default deve ser case-insensitive para camelCase");
    }

    private async Task InsertInboxMessageAsync(Guid id, string type, string contentJson)
    {
        var occurredOn = DateTime.UtcNow;
        await using DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();

        const string sql = """
            INSERT INTO ledger.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content::jsonb, @OccurredOnUtc)
            """;
        await connection.ExecuteAsync(sql, new { Id = id, Type = type, Content = contentJson, OccurredOnUtc = occurredOn });
    }

    private async Task ExecuteProcessInboxJobAsync()
    {
        await using AsyncServiceScope scope = Factory.Services.CreateAsyncScope();
        var job = ActivatorUtilities.CreateInstance<ProcessInboxJob>(scope.ServiceProvider);

        var context = Substitute.For<IJobExecutionContext>();
        context.CancellationToken.Returns(CancellationToken.None);

        await job.Execute(context);
    }

    private async Task<(DateTime? ProcessedOnUtc, string? Error)> GetInboxMessageStatusAsync(Guid inboxMessageId)
    {
        await using DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();

        const string sql = """
            SELECT processed_on_utc AS "ProcessedOnUtc", error AS "Error"
            FROM ledger.inbox_messages
            WHERE id = @Id
            """;
        var row = await connection.QuerySingleOrDefaultAsync<InboxMessageStatusRow>(sql, new { Id = inboxMessageId });
        return row is null ? (null, null) : (row.ProcessedOnUtc, row.Error);
    }

    private sealed class InboxMessageStatusRow
    {
        public DateTime? ProcessedOnUtc { get; init; }
        public string? Error { get; init; }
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

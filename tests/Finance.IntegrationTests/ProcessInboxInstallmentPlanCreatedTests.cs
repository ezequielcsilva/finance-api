using System.Data.Common;
using System.Net.Http.Json;
using System.Text.Json;
using Dapper;
using Finance.Common.Application.Data;
using Finance.IntegrationTests.Abstractions;
using Finance.Modules.Ledgers.Infrastructure.Inbox;
using Finance.Modules.Ledgers.Infrastructure.Outbox;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Quartz;
using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Testes de integração no padrão Evently: fluxo interno de InstallmentPlan via DomainEventHandler.
/// Criação/edição de plano gera planned transactions diretamente no ProcessOutboxJob, sem IntegrationEvent/Inbox.
/// </summary>
public sealed class ProcessInboxInstallmentPlanCreatedTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions SystemTextJsonOptions = new() { PropertyNameCaseInsensitive = true };

    /// <summary>
    /// Padrão Evently: ProcessOutboxJob processa InstallmentPlanCreatedDomainEvent e gera planned transactions
    /// internamente via DomainEventHandler (sem passar por Inbox/IntegrationEvent).
    /// </summary>
    [Fact]
    [Trait("Category", "Integration")]
    public async Task ProcessOutbox_WhenInstallmentPlanCreated_GeneratesPlannedTransactions()
    {
        await Factory.SeedTestDataAsync();
        await CleanLedgerInboxOutboxAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Pessoal Outbox Test");
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid creditCardAccountId = await HttpClient.CreateCreditCardAccountAsync(ledgerId, paymentAccountId);
        Guid planId = await HttpClient.CreateInstallmentPlanAsync(creditCardAccountId, "Compra teste ProcessOutbox");

        await ExecuteProcessOutboxJobAsync();

        var planned = await GetPlannedTransactionsOrThrowAsync();
        planned.Should().NotBeNull();
        var fromPlan = planned!.Where(p => p.SourceType == "InstallmentPlan" && p.SourceId == planId).ToList();
        fromPlan.Should().NotBeEmpty("ProcessOutboxJob deve gerar planned transactions via DomainEventHandler interno");
    }

    /// <summary>
    /// Verifica que ProcessOutboxJob processa mensagens legacy (trace_parent = NULL) sem falha.
    /// Simula outbox antigo sem propagação de trace.
    /// </summary>
    [Fact]
    [Trait("Category", "Integration")]
    public async Task ProcessOutbox_WithLegacyNullTraceParent_ProcessesSuccessfully()
    {
        await Factory.SeedTestDataAsync();
        await CleanLedgerInboxOutboxAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Trace Fallback Test");
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid creditCardAccountId = await HttpClient.CreateCreditCardAccountAsync(ledgerId, paymentAccountId);
        Guid planId = await HttpClient.CreateInstallmentPlanAsync(creditCardAccountId, "Plano para trace fallback");

        await ClearTraceContextFromOutboxAsync();

        await ExecuteProcessOutboxJobAsync();

        var planned = await GetPlannedTransactionsOrThrowAsync();
        planned.Should().NotBeNull();
        var fromPlan = planned!.Where(p => p.SourceType == "InstallmentPlan" && p.SourceId == planId).ToList();
        fromPlan.Should().NotBeEmpty("ProcessOutboxJob com trace_parent NULL deve processar e gerar planned transactions");
    }

    /// <summary>
    /// Mensagens de tipo desconhecido no inbox devem falhar com erro explícito (não silencioso).
    /// </summary>
    [Fact]
    [Trait("Category", "Integration")]
    public async Task ProcessInbox_WhenUnknownMessageType_RecordsError()
    {
        await Factory.SeedTestDataAsync();
        await CleanLedgerInboxOutboxAsync();

        Guid inboxMessageId = Guid.NewGuid();
        await InsertInboxMessageAsync(inboxMessageId, "UnknownEventType", """{"id":"00000000-0000-0000-0000-000000000001"}""");

        await ExecuteProcessInboxJobAsync();

        var (processedOnUtc, error) = await GetInboxMessageStatusAsync(inboxMessageId);
        processedOnUtc.Should().NotBeNull();
        error.Should().NotBeNullOrEmpty().And.Contain("Unknown inbox message type");
    }

    private async Task<List<PlannedTransactionDto>> GetPlannedTransactionsOrThrowAsync()
    {
        using var response = await HttpClient.GetAsync(new Uri("/api/v1/planned-transactions?from=2026-03-01&to=2026-03-31", UriKind.Relative));
        if (!response.IsSuccessStatusCode)
        {
            string body = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"GET /planned-transactions returned {(int)response.StatusCode}: {body}");
        }
        var planned = await response.Content.ReadFromJsonAsync<List<PlannedTransactionDto>>(SystemTextJsonOptions);
        return planned ?? [];
    }

    private async Task InsertInboxMessageAsync(Guid id, string type, string contentJson)
    {
        var occurredOn = DateTime.UtcNow;
        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();
        try
        {
            const string sql = """
                INSERT INTO ledger.inbox_messages(id, type, content, occurred_on_utc)
                VALUES (@Id, @Type, @Content::jsonb, @OccurredOnUtc)
                """;
            await connection.ExecuteAsync(sql, new { Id = id, Type = type, Content = contentJson, OccurredOnUtc = occurredOn });
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    private async Task ExecuteProcessInboxJobAsync()
    {
        AsyncServiceScope scope = Factory.Services.CreateAsyncScope();
        try
        {
            var job = ActivatorUtilities.CreateInstance<ProcessInboxJob>(scope.ServiceProvider);

            var context = Substitute.For<IJobExecutionContext>();
            context.CancellationToken.Returns(CancellationToken.None);

            await job.Execute(context);
        }
        finally
        {
            await scope.DisposeAsync();
        }
    }

    private async Task ExecuteProcessOutboxJobAsync()
    {
        AsyncServiceScope scope = Factory.Services.CreateAsyncScope();
        try
        {
            var job = ActivatorUtilities.CreateInstance<ProcessOutboxJob>(scope.ServiceProvider);

            var context = Substitute.For<IJobExecutionContext>();
            context.CancellationToken.Returns(CancellationToken.None);

            await job.Execute(context);
        }
        finally
        {
            await scope.DisposeAsync();
        }
    }

    private async Task ClearTraceContextFromOutboxAsync()
    {
        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();
        try
        {
            await connection.ExecuteAsync("""
                UPDATE ledger.outbox_messages
                SET trace_parent = NULL, trace_state = NULL
                WHERE processed_on_utc IS NULL
                """);
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    private async Task<(DateTime? ProcessedOnUtc, string? Error)> GetInboxMessageStatusAsync(Guid inboxMessageId)
    {
        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();
        try
        {
            const string sql = """
                SELECT processed_on_utc AS "ProcessedOnUtc", error AS "Error"
                FROM ledger.inbox_messages
                WHERE id = @Id
                """;
            var row = await connection.QuerySingleOrDefaultAsync<InboxMessageStatusRow>(sql, new { Id = inboxMessageId });
            return row is null ? (null, null) : (row.ProcessedOnUtc, row.Error);
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    private sealed record InboxMessageStatusRow(DateTime? ProcessedOnUtc, string? Error);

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

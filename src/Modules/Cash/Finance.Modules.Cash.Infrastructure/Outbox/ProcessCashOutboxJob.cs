using System.Data.Common;
using System.Diagnostics;
using Dapper;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Cash.Application;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Quartz;

namespace Finance.Modules.Cash.Infrastructure.Outbox;

[DisallowConcurrentExecution]
internal sealed class ProcessCashOutboxJob(
    IDbConnectionFactory dbConnectionFactory,
    IServiceScopeFactory serviceScopeFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<CashOutboxOptions> outboxOptions,
    ILogger<ProcessCashOutboxJob> logger) : IJob
{
    private const string Schema = "cash";

    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Cash - Beginning to process outbox messages");

        using Activity? jobActivity = OutboxTracePropagation.ActivitySource.StartActivity(
            "ProcessOutboxJob.Cash",
            ActivityKind.Internal);

        DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        try
        {
            DbTransaction transaction = await connection.BeginTransactionAsync();
            try
            {
                IReadOnlyList<OutboxMessageResponse> outboxMessages = await GetOutboxMessagesAsync(connection, transaction);

                foreach (OutboxMessageResponse outboxMessage in outboxMessages)
                {
                    Exception? exception = null;

                    ActivityContext? parentContext = OutboxTracePropagation.TryParseContext(outboxMessage.TraceParent, outboxMessage.TraceState);
                    using Activity? messageActivity = parentContext.HasValue
                        ? OutboxTracePropagation.ActivitySource.StartActivity("ProcessOutboxMessage", ActivityKind.Internal, parentContext.Value)
                        : OutboxTracePropagation.ActivitySource.StartActivity("ProcessOutboxMessage", ActivityKind.Internal);

                    messageActivity?.SetTag("outbox.message_id", outboxMessage.Id);
                    messageActivity?.SetTag("outbox.type", outboxMessage.Type);

                    try
                    {
                        var resolvedType = Type.GetType(outboxMessage.Type);
                        if (resolvedType is null)
                        {
                            throw new InvalidOperationException($"Cannot resolve type from outbox Type column: {outboxMessage.Type}");
                        }

                        var domainEvent = (IDomainEvent?)JsonConvert.DeserializeObject(
                            outboxMessage.Content,
                            resolvedType,
                            SerializerSettings.Instance);

                        if (domainEvent is not null)
                        {
                            using IServiceScope scope = serviceScopeFactory.CreateScope();

                            IEnumerable<IDomainEventHandler> handlers = DomainEventHandlersFactory.GetHandlers(
                                domainEvent.GetType(),
                                scope.ServiceProvider,
                                AssemblyReference.Assembly);

                            foreach (IDomainEventHandler domainEventHandler in handlers)
                            {
                                await domainEventHandler.Handle(domainEvent, context.CancellationToken);
                            }
                        }
                    }
                    catch (Exception caughtException)
                    {
                        logger.LogError(
                            caughtException,
                            "Cash - Exception while processing outbox message {MessageId}",
                            outboxMessage.Id);

                        exception = caughtException;
                    }

                    await UpdateOutboxMessageAsync(connection, transaction, outboxMessage, exception);
                }

                await transaction.CommitAsync();

                logger.LogInformation("Cash - Completed processing outbox messages");
            }
            finally
            {
                await transaction.DisposeAsync();
            }
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    private async Task<IReadOnlyList<OutboxMessageResponse>> GetOutboxMessagesAsync(
        DbConnection connection,
        DbTransaction transaction)
    {
        string sql = $"""
            SELECT
                id AS {nameof(OutboxMessageResponse.Id)},
                type AS {nameof(OutboxMessageResponse.Type)},
                content AS {nameof(OutboxMessageResponse.Content)},
                trace_parent AS {nameof(OutboxMessageResponse.TraceParent)},
                trace_state AS {nameof(OutboxMessageResponse.TraceState)}
            FROM {Schema}.outbox_messages
            WHERE processed_on_utc IS NULL
            ORDER BY occurred_on_utc
            LIMIT {outboxOptions.Value.BatchSize}
            FOR UPDATE
            """;

        IEnumerable<OutboxMessageResponse> messages = await connection.QueryAsync<OutboxMessageResponse>(
            sql,
            transaction: transaction)
;

        return messages.ToList();
    }

    private async Task UpdateOutboxMessageAsync(
        DbConnection connection,
        DbTransaction transaction,
        OutboxMessageResponse outboxMessage,
        Exception? exception)
    {
        const string sql = """
            UPDATE cash.outbox_messages
            SET processed_on_utc = @ProcessedOnUtc,
                error = @Error
            WHERE id = @Id
            """;

        await connection.ExecuteAsync(
            sql,
            new
            {
                outboxMessage.Id,
                ProcessedOnUtc = dateTimeProvider.UtcNow,
                Error = exception?.ToString()
            },
            transaction: transaction)
;
    }

    internal sealed record OutboxMessageResponse(Guid Id, string Type, string Content, string? TraceParent, string? TraceState);
}

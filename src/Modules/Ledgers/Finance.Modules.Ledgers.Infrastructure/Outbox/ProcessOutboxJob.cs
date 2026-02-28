using System.Data;
using System.Data.Common;
using System.Diagnostics;
using Dapper;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Ledgers.Application;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Quartz;

namespace Finance.Modules.Ledgers.Infrastructure.Outbox;

[DisallowConcurrentExecution]
internal sealed class ProcessOutboxJob(
    IDbConnectionFactory dbConnectionFactory,
    IServiceScopeFactory serviceScopeFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<OutboxOptions> outboxOptions,
    ILogger<ProcessOutboxJob> logger) : IJob
{
    private const string Schema = "ledger";

    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Ledger - Beginning to process outbox messages");

        using Activity? jobActivity = OutboxTracePropagation.ActivitySource.StartActivity(
            "ProcessOutboxJob.Ledger",
            ActivityKind.Internal);

        DbConnection connection = await dbConnectionFactory.OpenConnectionAsync().ConfigureAwait(false);
        try
        {
            DbTransaction transaction = await connection.BeginTransactionAsync().ConfigureAwait(false);
            try
            {
                IReadOnlyList<OutboxMessageResponse> outboxMessages = await GetOutboxMessagesAsync(connection, transaction).ConfigureAwait(false);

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
                        Type? resolvedType = Type.GetType(outboxMessage.Type);
                        if (resolvedType is null)
                        {
                            throw new InvalidOperationException($"Cannot resolve type from outbox Type column: {outboxMessage.Type}");
                        }

                        IDomainEvent? domainEvent = (IDomainEvent?)JsonConvert.DeserializeObject(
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
                                await domainEventHandler.Handle(domainEvent, context.CancellationToken).ConfigureAwait(false);
                            }
                        }
                    }
                    catch (Exception caughtException)
                    {
                        logger.LogError(
                            caughtException,
                            "Ledger - Exception while processing outbox message {MessageId}",
                            outboxMessage.Id);

                        exception = caughtException;
                    }

                    await UpdateOutboxMessageAsync(connection, transaction, outboxMessage, exception).ConfigureAwait(false);
                }

                await transaction.CommitAsync().ConfigureAwait(false);

                logger.LogInformation("Ledger - Completed processing outbox messages");
            }
            finally
            {
                await transaction.DisposeAsync().ConfigureAwait(false);
            }
        }
        finally
        {
            await connection.DisposeAsync().ConfigureAwait(false);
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
            .ConfigureAwait(false);

        return messages.ToList();
    }

    private async Task UpdateOutboxMessageAsync(
        DbConnection connection,
        DbTransaction transaction,
        OutboxMessageResponse outboxMessage,
        Exception? exception)
    {
        const string sql = """
            UPDATE ledger.outbox_messages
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
            .ConfigureAwait(false);
    }

    internal sealed record OutboxMessageResponse(Guid Id, string Type, string Content, string? TraceParent, string? TraceState);
}

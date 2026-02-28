using System.Data.Common;
using Dapper;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Analytics.Infrastructure;
using Finance.Modules.Ledgers.IntegrationEvents;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Quartz;

namespace Finance.Modules.Analytics.Infrastructure.Inbox;

[DisallowConcurrentExecution]
internal sealed class ProcessAnalyticsInboxJob(
    IDbConnectionFactory dbConnectionFactory,
    IServiceScopeFactory serviceScopeFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<AnalyticsInboxOptions> inboxOptions,
    ILogger<ProcessAnalyticsInboxJob> logger) : IJob
{
    private const string Schema = "analytics";

    private static readonly IReadOnlyDictionary<string, Type> IntegrationEventTypeMap = new Dictionary<string, Type>(StringComparer.Ordinal)
    {
        [nameof(TransactionCreatedIntegrationEvent)] = typeof(TransactionCreatedIntegrationEvent),
        [nameof(LedgerCreatedIntegrationEvent)] = typeof(LedgerCreatedIntegrationEvent),
        [nameof(PlannedTransactionScheduledIntegrationEvent)] = typeof(PlannedTransactionScheduledIntegrationEvent),
        // Retrocompatibilidade: mensagens antigas usavam FullName
        ["Finance.Modules.Ledgers.IntegrationEvents.TransactionCreatedIntegrationEvent"] = typeof(TransactionCreatedIntegrationEvent),
        ["Finance.Modules.Ledgers.IntegrationEvents.LedgerCreatedIntegrationEvent"] = typeof(LedgerCreatedIntegrationEvent),
        ["Finance.Modules.Ledgers.IntegrationEvents.PlannedTransactionScheduledIntegrationEvent"] = typeof(PlannedTransactionScheduledIntegrationEvent)
    };

    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Analytics - Beginning to process inbox messages");

        DbConnection connection = await dbConnectionFactory.OpenConnectionAsync().ConfigureAwait(false);
        DbTransaction transaction;
        try
        {
            transaction = await connection.BeginTransactionAsync().ConfigureAwait(false);
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }

        try
        {
            IReadOnlyList<InboxMessageResponse> inboxMessages = await GetInboxMessagesAsync(connection, transaction).ConfigureAwait(false);

            foreach (InboxMessageResponse inboxMessage in inboxMessages)
            {
                Exception? exception = null;

                try
                {
                    Type? eventType = IntegrationEventTypeMap.GetValueOrDefault(inboxMessage.Type);
                    if (eventType is null)
                    {
                        exception = new InvalidOperationException($"Unknown inbox message type: {inboxMessage.Type}");
                        logger.LogWarning("Analytics - Unknown inbox message type {Type}, message {MessageId}", inboxMessage.Type, inboxMessage.Id);
                    }
                    else
                    {
                        var integrationEvent = (IIntegrationEvent?)JsonConvert.DeserializeObject(
                            inboxMessage.Content,
                            eventType,
                            SerializerSettings.Instance);

                        if (integrationEvent is not null)
                        {
                            using IServiceScope scope = serviceScopeFactory.CreateScope();

                            IEnumerable<IIntegrationEventHandler> handlers = IntegrationEventHandlersFactory.GetHandlers(
                                integrationEvent.GetType(),
                                scope.ServiceProvider,
                                typeof(AnalyticsModule).Assembly);

                            foreach (IIntegrationEventHandler handler in handlers)
                            {
                                await handler.Handle(integrationEvent, context.CancellationToken).ConfigureAwait(false);
                            }
                        }
                    }
                }
                catch (Exception caughtException)
                {
                    logger.LogError(
                        caughtException,
                        "Analytics - Exception while processing inbox message {MessageId}",
                        inboxMessage.Id);

                    exception = caughtException;
                }

                await UpdateInboxMessageAsync(connection, transaction, inboxMessage, exception).ConfigureAwait(false);
            }

            await transaction.CommitAsync().ConfigureAwait(false);

            logger.LogInformation("Analytics - Completed processing inbox messages");
        }
        finally
        {
            await transaction.DisposeAsync().ConfigureAwait(false);
            await connection.DisposeAsync().ConfigureAwait(false);
        }
    }

    private async Task<IReadOnlyList<InboxMessageResponse>> GetInboxMessagesAsync(
        DbConnection connection,
        DbTransaction transaction)
    {
        string sql = $"""
            SELECT
                id AS {nameof(InboxMessageResponse.Id)},
                type AS {nameof(InboxMessageResponse.Type)},
                content AS {nameof(InboxMessageResponse.Content)}
            FROM {Schema}.inbox_messages
            WHERE processed_on_utc IS NULL
            ORDER BY occurred_on_utc
            LIMIT {inboxOptions.Value.BatchSize}
            FOR UPDATE
            """;

        IEnumerable<InboxMessageResponse> messages = await connection.QueryAsync<InboxMessageResponse>(
            sql,
            transaction: transaction).ConfigureAwait(false);

        return messages.ToList();
    }

    private async Task UpdateInboxMessageAsync(
        DbConnection connection,
        DbTransaction transaction,
        InboxMessageResponse inboxMessage,
        Exception? exception)
    {
        const string sql = """
            UPDATE analytics.inbox_messages
            SET processed_on_utc = @ProcessedOnUtc,
                error = @Error
            WHERE id = @Id
            """;

        await connection.ExecuteAsync(
            sql,
            new
            {
                inboxMessage.Id,
                ProcessedOnUtc = dateTimeProvider.UtcNow,
                Error = exception?.ToString()
            },
            transaction: transaction).ConfigureAwait(false);
    }

    internal sealed record InboxMessageResponse(Guid Id, string Type, string Content);
}

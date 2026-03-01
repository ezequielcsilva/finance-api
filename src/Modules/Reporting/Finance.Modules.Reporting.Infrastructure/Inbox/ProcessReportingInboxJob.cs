using System.Data.Common;
using Dapper;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Reporting.Infrastructure;
using Finance.Modules.Reporting.Infrastructure.Database;
using Finance.Modules.Cash.IntegrationEvents;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Quartz;

namespace Finance.Modules.Reporting.Infrastructure.Inbox;

[DisallowConcurrentExecution]
internal sealed class ProcessReportingInboxJob(
    IDbConnectionFactory dbConnectionFactory,
    IServiceScopeFactory serviceScopeFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<ReportingInboxOptions> inboxOptions,
    ILogger<ProcessReportingInboxJob> logger) : IJob
{
    private const string Schema = Schemas.Reporting;

    private static readonly IReadOnlyDictionary<string, Type> IntegrationEventTypeMap = new Dictionary<string, Type>(StringComparer.Ordinal)
    {
        [nameof(TransactionCreatedIntegrationEvent)] = typeof(TransactionCreatedIntegrationEvent),
        [nameof(LedgerCreatedIntegrationEvent)] = typeof(LedgerCreatedIntegrationEvent),
        ["Finance.Modules.Cash.IntegrationEvents.TransactionCreatedIntegrationEvent"] = typeof(TransactionCreatedIntegrationEvent),
        ["Finance.Modules.Cash.IntegrationEvents.LedgerCreatedIntegrationEvent"] = typeof(LedgerCreatedIntegrationEvent),
        ["Finance.Modules.Ledgers.IntegrationEvents.TransactionCreatedIntegrationEvent"] = typeof(TransactionCreatedIntegrationEvent),
        ["Finance.Modules.Ledgers.IntegrationEvents.LedgerCreatedIntegrationEvent"] = typeof(LedgerCreatedIntegrationEvent)
    };

    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Reporting - Beginning to process inbox messages");

        DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        DbTransaction transaction;
        try
        {
            transaction = await connection.BeginTransactionAsync();
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }

        try
        {
            IReadOnlyList<InboxMessageResponse> inboxMessages = await GetInboxMessagesAsync(connection, transaction);

            foreach (InboxMessageResponse inboxMessage in inboxMessages)
            {
                Exception? exception = null;

                try
                {
                    Type? eventType = IntegrationEventTypeMap.GetValueOrDefault(inboxMessage.Type);
                    if (eventType is null)
                    {
                        exception = new InvalidOperationException($"Unknown inbox message type: {inboxMessage.Type}");
                        logger.LogWarning("Reporting - Unknown inbox message type {Type}, message {MessageId}", inboxMessage.Type, inboxMessage.Id);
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
                                typeof(ReportingModule).Assembly);

                            foreach (IIntegrationEventHandler handler in handlers)
                            {
                                await handler.Handle(integrationEvent, context.CancellationToken);
                            }
                        }
                    }
                }
                catch (Exception caughtException)
                {
                    logger.LogError(
                        caughtException,
                        "Reporting - Exception while processing inbox message {MessageId}",
                        inboxMessage.Id);

                    exception = caughtException;
                }

                await UpdateInboxMessageAsync(connection, transaction, inboxMessage, exception);
            }

            await transaction.CommitAsync();

            logger.LogInformation("Reporting - Completed processing inbox messages");
        }
        finally
        {
            await transaction.DisposeAsync();
            await connection.DisposeAsync();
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
            transaction: transaction);

        return messages.ToList();
    }

    private async Task UpdateInboxMessageAsync(
        DbConnection connection,
        DbTransaction transaction,
        InboxMessageResponse inboxMessage,
        Exception? exception)
    {
        string sql = $"""
            UPDATE {Schema}.inbox_messages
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
            transaction: transaction);
    }

    internal sealed record InboxMessageResponse(Guid Id, string Type, string Content);
}

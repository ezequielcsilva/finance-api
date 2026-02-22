using System.Data.Common;
using Dapper;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Analytics.Infrastructure;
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

    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Analytics - Beginning to process inbox messages");

        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        await using DbTransaction transaction = await connection.BeginTransactionAsync();

        IReadOnlyList<InboxMessageResponse> inboxMessages = await GetInboxMessagesAsync(connection, transaction);

        foreach (InboxMessageResponse inboxMessage in inboxMessages)
        {
            Exception? exception = null;

            try
            {
                IIntegrationEvent? integrationEvent = JsonConvert.DeserializeObject<IIntegrationEvent>(
                    inboxMessage.Content,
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
                        await handler.Handle(integrationEvent, context.CancellationToken);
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

            await UpdateInboxMessageAsync(connection, transaction, inboxMessage, exception);
        }

        await transaction.CommitAsync();

        logger.LogInformation("Analytics - Completed processing inbox messages");
    }

    private async Task<IReadOnlyList<InboxMessageResponse>> GetInboxMessagesAsync(
        DbConnection connection,
        DbTransaction transaction)
    {
        string sql = $"""
            SELECT
                id AS {nameof(InboxMessageResponse.Id)},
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
            transaction: transaction);
    }

    internal sealed record InboxMessageResponse(Guid Id, string Content);
}

using System.Data.Common;
using Dapper;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Cash.Presentation;
using Finance.Modules.CreditCards.IntegrationEvents;
using Finance.Modules.Imports.IntegrationEvents;
using Finance.Modules.Pockets.IntegrationEvents;
using Finance.Modules.Tenancy.IntegrationEvents;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Finance.Modules.Cash.Infrastructure.Inbox;

internal sealed class CashInboxProcessor(
    IDbConnectionFactory dbConnectionFactory,
    IServiceScopeFactory serviceScopeFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<InboxOptions> inboxOptions) : ICashInboxProcessor
{
    private const string Schema = "cash";

    private static readonly IReadOnlyDictionary<string, Type> IntegrationEventTypeMap = new Dictionary<string, Type>(StringComparer.Ordinal)
    {
        [nameof(PaymentCreatedIntegrationEvent)] = typeof(PaymentCreatedIntegrationEvent),
        [nameof(DepositRequestedIntegrationEvent)] = typeof(DepositRequestedIntegrationEvent),
        [nameof(WithdrawRequestedIntegrationEvent)] = typeof(WithdrawRequestedIntegrationEvent),
        [nameof(ImportsConfirmedIntegrationEvent)] = typeof(ImportsConfirmedIntegrationEvent),
        [nameof(TenantCreatedIntegrationEvent)] = typeof(TenantCreatedIntegrationEvent),
        [nameof(SubscriptionPlanUpgradedIntegrationEvent)] = typeof(SubscriptionPlanUpgradedIntegrationEvent)
    };

    public async Task<int> ProcessPendingBatchAsync(CancellationToken cancellationToken = default)
    {
        DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        try
        {
            DbTransaction transaction = await connection.BeginTransactionAsync(cancellationToken);
            try
            {
                IReadOnlyList<InboxMessageResponse> inboxMessages = await GetInboxMessagesAsync(connection, transaction, cancellationToken);

                foreach (InboxMessageResponse inboxMessage in inboxMessages)
                {
                    Exception? exception = null;

                    try
                    {
                        Type? eventType = IntegrationEventTypeMap.GetValueOrDefault(inboxMessage.Type);
                        if (eventType is null)
                        {
                            exception = new InvalidOperationException($"Unknown inbox message type: {inboxMessage.Type}");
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
                                    AssemblyReference.Assembly);

                                foreach (IIntegrationEventHandler handler in handlers)
                                {
                                    await handler.Handle(integrationEvent, cancellationToken);
                                }
                            }
                        }
                    }
                    catch (Exception caughtException)
                    {
                        exception = caughtException;
                    }

                    await UpdateInboxMessageAsync(connection, transaction, inboxMessage, exception, cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);

                return inboxMessages.Count;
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

    private async Task<IReadOnlyList<InboxMessageResponse>> GetInboxMessagesAsync(
        DbConnection connection,
        DbTransaction transaction,
        CancellationToken cancellationToken)
    {
        int batchSize = inboxOptions.Value.BatchSize;
        string sql = $"""
            SELECT
                id AS {nameof(InboxMessageResponse.Id)},
                type AS {nameof(InboxMessageResponse.Type)},
                content AS {nameof(InboxMessageResponse.Content)}
            FROM {Schema}.inbox_messages
            WHERE processed_on_utc IS NULL
            ORDER BY occurred_on_utc
            LIMIT {batchSize}
            FOR UPDATE
            """;

        IEnumerable<InboxMessageResponse> messages = await connection.QueryAsync<InboxMessageResponse>(
            new CommandDefinition(sql, transaction: transaction, cancellationToken: cancellationToken))
;

        return messages.ToList();
    }

    private async Task UpdateInboxMessageAsync(
        DbConnection connection,
        DbTransaction transaction,
        InboxMessageResponse inboxMessage,
        Exception? exception,
        CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE cash.inbox_messages
            SET processed_on_utc = @ProcessedOnUtc,
                error = @Error
            WHERE id = @Id
            """;

        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    inboxMessage.Id,
                    ProcessedOnUtc = dateTimeProvider.UtcNow,
                    Error = exception?.ToString()
                },
                transaction: transaction,
                cancellationToken: cancellationToken))
;
    }

    private sealed record InboxMessageResponse(Guid Id, string Type, string Content);
}

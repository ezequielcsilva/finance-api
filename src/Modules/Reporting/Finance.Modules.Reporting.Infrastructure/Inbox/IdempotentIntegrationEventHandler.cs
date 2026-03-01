using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Inbox;
using Finance.Modules.Reporting.Infrastructure.Database;

namespace Finance.Modules.Reporting.Infrastructure.Inbox;

internal sealed class IdempotentIntegrationEventHandler<TIntegrationEvent>(
    IIntegrationEventHandler<TIntegrationEvent> decorated,
    IDbConnectionFactory dbConnectionFactory)
    : IIntegrationEventHandler<TIntegrationEvent>
    where TIntegrationEvent : IIntegrationEvent
{
    private const string Schema = Schemas.Reporting;

    public async Task Handle(
        TIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        try
        {
            var inboxMessageConsumer = new InboxMessageConsumer(integrationEvent.Id, decorated.GetType().Name);

            if (await InboxConsumerExistsAsync(connection, inboxMessageConsumer))
            {
                return;
            }

            await decorated.Handle(integrationEvent, cancellationToken);

            await InsertInboxConsumerAsync(connection, inboxMessageConsumer);
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((TIntegrationEvent)integrationEvent, cancellationToken);

    private static async Task<bool> InboxConsumerExistsAsync(
        DbConnection dbConnection,
        InboxMessageConsumer inboxMessageConsumer)
    {
        string sql = $"""
            SELECT EXISTS(
                SELECT 1
                FROM {Schema}.inbox_message_consumers
                WHERE inbox_message_id = @InboxMessageId AND
                      name = @Name
            )
            """;

        return await dbConnection.ExecuteScalarAsync<bool>(sql, inboxMessageConsumer);
    }

    private static async Task InsertInboxConsumerAsync(
        DbConnection dbConnection,
        InboxMessageConsumer inboxMessageConsumer)
    {
        string sql = $"""
            INSERT INTO {Schema}.inbox_message_consumers(inbox_message_id, name)
            VALUES (@InboxMessageId, @Name)
            """;

        await dbConnection.ExecuteAsync(sql, inboxMessageConsumer);
    }
}

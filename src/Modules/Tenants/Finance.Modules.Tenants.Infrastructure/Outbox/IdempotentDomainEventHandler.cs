using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Outbox;

namespace Finance.Modules.Tenants.Infrastructure.Outbox;

internal sealed class IdempotentDomainEventHandler<TDomainEvent>(
    IDomainEventHandler<TDomainEvent> decorated,
    IDbConnectionFactory dbConnectionFactory)
    : IDomainEventHandler<TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    private const string Schema = "tenancy";

    public async Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        DbConnection connection = await dbConnectionFactory.OpenConnectionAsync().ConfigureAwait(false);
        try
        {
            var outboxMessageConsumer = new OutboxMessageConsumer(domainEvent.Id, decorated.GetType().Name);

            if (await OutboxConsumerExistsAsync(connection, outboxMessageConsumer).ConfigureAwait(false))
            {
                return;
            }

            await decorated.Handle(domainEvent, cancellationToken).ConfigureAwait(false);

            await InsertOutboxConsumerAsync(connection, outboxMessageConsumer).ConfigureAwait(false);
        }
        finally
        {
            await connection.DisposeAsync().ConfigureAwait(false);
        }
    }

    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((TDomainEvent)domainEvent, cancellationToken);

    private static async Task<bool> OutboxConsumerExistsAsync(
        DbConnection dbConnection,
        OutboxMessageConsumer outboxMessageConsumer)
    {
        string sql = $"""
            SELECT EXISTS(
                SELECT 1
                FROM {Schema}.outbox_message_consumers
                WHERE outbox_message_id = @OutboxMessageId AND
                      name = @Name
            )
            """;

        return await dbConnection.ExecuteScalarAsync<bool>(sql, outboxMessageConsumer).ConfigureAwait(false);
    }

    private static async Task InsertOutboxConsumerAsync(
        DbConnection dbConnection,
        OutboxMessageConsumer outboxMessageConsumer)
    {
        string sql = $"""
            INSERT INTO {Schema}.outbox_message_consumers(outbox_message_id, name)
            VALUES (@OutboxMessageId, @Name)
            """;

        await dbConnection.ExecuteAsync(sql, outboxMessageConsumer).ConfigureAwait(false);
    }
}

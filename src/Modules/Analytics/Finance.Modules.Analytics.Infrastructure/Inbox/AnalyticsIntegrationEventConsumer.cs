using System.Data;
using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Ledgers.IntegrationEvents;
using MassTransit;
using Newtonsoft.Json;

namespace Finance.Modules.Analytics.Infrastructure.Inbox;

internal sealed class TransactionCreatedAnalyticsConsumer(IDbConnectionFactory dbConnectionFactory)
    : IConsumer<TransactionCreatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<TransactionCreatedIntegrationEvent> context)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        TransactionCreatedIntegrationEvent integrationEvent = context.Message;
        object inboxMessage = new
        {
            integrationEvent.Id,
            Type = integrationEvent.GetType().FullName,
            Content = JsonConvert.SerializeObject(integrationEvent, SerializerSettings.Instance),
            integrationEvent.OccurredOnUtc
        };

        const string sql = """
            INSERT INTO analytics.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content, @OccurredOnUtc)
            """;

        await connection.ExecuteAsync(sql, inboxMessage);
    }
}

internal sealed class LedgerCreatedAnalyticsConsumer(IDbConnectionFactory dbConnectionFactory)
    : IConsumer<LedgerCreatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<LedgerCreatedIntegrationEvent> context)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        LedgerCreatedIntegrationEvent integrationEvent = context.Message;
        object inboxMessage = new
        {
            integrationEvent.Id,
            Type = integrationEvent.GetType().FullName,
            Content = JsonConvert.SerializeObject(integrationEvent, SerializerSettings.Instance),
            integrationEvent.OccurredOnUtc
        };

        const string sql = """
            INSERT INTO analytics.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content, @OccurredOnUtc)
            """;

        await connection.ExecuteAsync(sql, inboxMessage);
    }
}

internal sealed class PlannedTransactionScheduledAnalyticsConsumer(IDbConnectionFactory dbConnectionFactory)
    : IConsumer<PlannedTransactionScheduledIntegrationEvent>
{
    public async Task Consume(ConsumeContext<PlannedTransactionScheduledIntegrationEvent> context)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        PlannedTransactionScheduledIntegrationEvent integrationEvent = context.Message;
        object inboxMessage = new
        {
            integrationEvent.Id,
            Type = integrationEvent.GetType().FullName,
            Content = JsonConvert.SerializeObject(integrationEvent, SerializerSettings.Instance),
            integrationEvent.OccurredOnUtc
        };

        const string sql = """
            INSERT INTO analytics.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content, @OccurredOnUtc)
            """;

        await connection.ExecuteAsync(sql, inboxMessage);
    }
}

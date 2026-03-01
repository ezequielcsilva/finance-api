using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using MassTransit;
using Newtonsoft.Json;

namespace Finance.Modules.Cash.Infrastructure.Inbox;

internal sealed class IntegrationEventConsumer<TIntegrationEvent>(IDbConnectionFactory dbConnectionFactory)
    : IConsumer<TIntegrationEvent>
    where TIntegrationEvent : class, IIntegrationEvent
{
    public async Task Consume(ConsumeContext<TIntegrationEvent> context)
    {
        TIntegrationEvent integrationEvent = context.Message;

        DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        try
        {
            var inboxMessage = new
            {
                integrationEvent.Id,
                Type = integrationEvent.GetType().Name,
                Content = JsonConvert.SerializeObject(integrationEvent, SerializerSettings.Instance),
                integrationEvent.OccurredOnUtc
            };

            const string sql = """
            INSERT INTO cash.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content::jsonb, @OccurredOnUtc)
            """;

            await connection.ExecuteAsync(sql, inboxMessage);
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }
}

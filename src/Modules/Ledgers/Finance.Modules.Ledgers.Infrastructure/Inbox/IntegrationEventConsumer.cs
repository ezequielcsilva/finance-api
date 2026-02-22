using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Tenants.IntegrationEvents;
using MassTransit;
using Newtonsoft.Json;

namespace Finance.Modules.Ledgers.Infrastructure.Inbox;

internal sealed class TenantCreatedIntegrationEventConsumer(IDbConnectionFactory dbConnectionFactory)
    : IConsumer<TenantCreatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<TenantCreatedIntegrationEvent> context)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        TenantCreatedIntegrationEvent integrationEvent = context.Message;

        var inboxMessage = new
        {
            integrationEvent.Id,
            Type = integrationEvent.GetType().Name,
            Content = JsonConvert.SerializeObject(integrationEvent, SerializerSettings.Instance),
            integrationEvent.OccurredOnUtc
        };

        const string sql = """
            INSERT INTO ledger.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content, @OccurredOnUtc)
            """;

        await connection.ExecuteAsync(sql, inboxMessage);
    }
}

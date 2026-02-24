using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Tenants.IntegrationEvents;
using MassTransit;
using Newtonsoft.Json;

namespace Finance.Modules.Ledgers.Infrastructure.Inbox;

internal sealed class SubscriptionPlanUpgradedIntegrationEventConsumer(IDbConnectionFactory dbConnectionFactory)
    : IConsumer<SubscriptionPlanUpgradedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<SubscriptionPlanUpgradedIntegrationEvent> context)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        SubscriptionPlanUpgradedIntegrationEvent integrationEvent = context.Message;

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

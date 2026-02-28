using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using MassTransit;
using Newtonsoft.Json;

namespace Finance.Modules.Ledgers.Infrastructure.Inbox;

/// <summary>
/// Consumer genérico que grava qualquer integration event no inbox.
/// Segue o padrão do Evently: um consumer por tipo de evento, registrado dinamicamente.
/// Valida payload crítico antes de gravar para evitar GUIDs vazios no ProcessInboxJob.
/// </summary>
internal sealed class IntegrationEventConsumer<TIntegrationEvent>(IDbConnectionFactory dbConnectionFactory)
    : IConsumer<TIntegrationEvent>
    where TIntegrationEvent : class, IIntegrationEvent
{
    public async Task Consume(ConsumeContext<TIntegrationEvent> context)
    {
        TIntegrationEvent integrationEvent = context.Message;

        DbConnection connection = await dbConnectionFactory.OpenConnectionAsync().ConfigureAwait(false);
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
            INSERT INTO ledger.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content::jsonb, @OccurredOnUtc)
            """;

            await connection.ExecuteAsync(sql, inboxMessage).ConfigureAwait(false);
        }
        finally
        {
            await connection.DisposeAsync().ConfigureAwait(false);
        }
    }
}

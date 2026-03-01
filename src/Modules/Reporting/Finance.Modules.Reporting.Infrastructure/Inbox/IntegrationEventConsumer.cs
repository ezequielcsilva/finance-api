using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Reporting.Infrastructure.Database;
using MassTransit;
using Newtonsoft.Json;

namespace Finance.Modules.Reporting.Infrastructure.Inbox;

/// <summary>
/// Consumer genérico que grava qualquer integration event no inbox do Reporting.
/// Padrão Evently: um consumer por tipo de evento, registrado dinamicamente.
/// </summary>
internal sealed class IntegrationEventConsumer<TIntegrationEvent>(IDbConnectionFactory dbConnectionFactory)
    : IConsumer<TIntegrationEvent>
    where TIntegrationEvent : class, IIntegrationEvent
{
    public async Task Consume(ConsumeContext<TIntegrationEvent> context)
    {
        DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        try
        {
            TIntegrationEvent integrationEvent = context.Message;

            var inboxMessage = new
            {
                integrationEvent.Id,
                Type = integrationEvent.GetType().Name,
                Content = JsonConvert.SerializeObject(integrationEvent, SerializerSettings.Instance),
                integrationEvent.OccurredOnUtc
            };

            string sql = $"""
                INSERT INTO {Schemas.Reporting}.inbox_messages(id, type, content, occurred_on_utc)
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

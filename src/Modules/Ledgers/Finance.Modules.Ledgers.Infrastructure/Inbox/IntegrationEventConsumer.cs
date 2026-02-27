using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Ledgers.IntegrationEvents;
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

        if (integrationEvent is InstallmentPlanCreatedIntegrationEvent ev &&
            (ev.TenantId == Guid.Empty || ev.InstallmentPlanId == Guid.Empty))
        {
            throw new InvalidOperationException(
                "InstallmentPlanCreatedIntegrationEvent requires non-empty TenantId and InstallmentPlanId. " +
                $"Received TenantId={ev.TenantId}, InstallmentPlanId={ev.InstallmentPlanId}. " +
                "Check message publisher serialization (ProcessOutboxJob/MassTransit).");
        }

        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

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

        await connection.ExecuteAsync(sql, inboxMessage);
    }
}

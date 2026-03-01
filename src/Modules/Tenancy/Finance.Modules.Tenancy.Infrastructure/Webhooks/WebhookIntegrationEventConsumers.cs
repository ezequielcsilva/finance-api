using System.Text.Json;
using Finance.Modules.Tenancy.Application.Abstractions.Webhooks;
using Finance.Modules.Tenancy.Domain.Webhooks;
using Finance.Modules.Tenancy.IntegrationEvents;
using MassTransit;

namespace Finance.Modules.Tenancy.Infrastructure.Webhooks;

internal sealed class TenantCreatedWebhookConsumer(IWebhookEnqueueService enqueueService) : IConsumer<TenantCreatedIntegrationEvent>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    public async Task Consume(ConsumeContext<TenantCreatedIntegrationEvent> context)
    {
        TenantCreatedIntegrationEvent e = context.Message;
        string payload = JsonSerializer.Serialize(new
        {
            e.TenantId,
            e.Name,
            e.PlanCode
        }, JsonOptions);

        await enqueueService.EnqueueAsync(e.TenantId, WebhookEventTypes.TenantCreated, payload, context.CancellationToken);
    }
}

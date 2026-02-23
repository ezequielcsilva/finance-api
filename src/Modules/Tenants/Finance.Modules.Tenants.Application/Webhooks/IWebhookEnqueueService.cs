namespace Finance.Modules.Tenants.Application.Webhooks;

public interface IWebhookEnqueueService
{
    Task EnqueueAsync(Guid tenantId, string eventType, string payloadJson, CancellationToken cancellationToken = default);
}

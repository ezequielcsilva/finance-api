namespace Finance.Modules.Tenancy.Application.Abstractions.Webhooks;

public interface IWebhookEnqueueService
{
    Task EnqueueAsync(Guid tenantId, string eventType, string payloadJson, CancellationToken cancellationToken = default);
}

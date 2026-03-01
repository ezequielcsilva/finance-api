using Finance.Common.Application.Messaging;
using Finance.Modules.Tenancy.Application.Abstractions.Webhooks;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Domain.Webhooks;

namespace Finance.Modules.Tenancy.Application.Webhooks.GetWebhookDeliveries;

internal sealed class GetWebhookDeliveriesHandler(
    IWebhookSubscriptionRepository subscriptionRepository,
    IWebhookDeliveryRepository deliveryRepository,
    ICurrentTenant currentTenant) : IQueryHandler<GetWebhookDeliveriesQuery, IReadOnlyList<WebhookDeliveryResponse>>
{
    public async Task<Result<IReadOnlyList<WebhookDeliveryResponse>>> Handle(
        GetWebhookDeliveriesQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        WebhookSubscription? subscription = await subscriptionRepository.FindByIdAsync(tenantId, request.SubscriptionId, cancellationToken);
        if (subscription is null)
        {
            return Result.Failure<IReadOnlyList<WebhookDeliveryResponse>>(Error.NotFound("Webhook.NotFound", "Inscrição não encontrada."));
        }

        IReadOnlyList<WebhookDelivery> deliveries = await deliveryRepository.GetBySubscriptionIdAsync(
            tenantId,
            request.SubscriptionId,
            request.Limit,
            cancellationToken);

        var response = deliveries
            .Select(d => new WebhookDeliveryResponse(
                d.Id,
                d.EventType,
                d.AttemptCount,
                d.Status,
                d.CreatedAtUtc,
                d.LastAttemptAtUtc,
                d.ResponseStatusCode,
                d.ErrorMessage))
            .ToList();

        return Result.Success<IReadOnlyList<WebhookDeliveryResponse>>(response);
    }
}

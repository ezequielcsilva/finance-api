using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Webhooks.GetWebhookSubscriptions;

internal sealed class GetWebhookSubscriptionsHandler(
    IWebhookSubscriptionRepository repository,
    ICurrentTenant currentTenant) : IQueryHandler<GetWebhookSubscriptionsQuery, IReadOnlyList<WebhookSubscriptionResponse>>
{
    public async Task<Result<IReadOnlyList<WebhookSubscriptionResponse>>> Handle(
        GetWebhookSubscriptionsQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        var subscriptions = await repository.GetByTenantIdAsync(tenantId, cancellationToken).ConfigureAwait(false);

        var response = subscriptions
            .Select(s => new WebhookSubscriptionResponse(
                s.Id,
                s.Url,
                s.Events,
                s.IsActive,
                s.CreatedAtUtc))
            .ToList();

        return Result.Success<IReadOnlyList<WebhookSubscriptionResponse>>(response);
    }
}

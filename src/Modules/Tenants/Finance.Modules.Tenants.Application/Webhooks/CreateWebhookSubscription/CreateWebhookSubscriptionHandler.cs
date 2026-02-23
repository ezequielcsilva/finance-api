using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Webhooks.CreateWebhookSubscription;

internal sealed class CreateWebhookSubscriptionHandler(
    IWebhookSubscriptionRepository repository,
    ICurrentTenant currentTenant,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateWebhookSubscriptionCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateWebhookSubscriptionCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        foreach (string evt in request.Events)
        {
            if (!WebhookEventTypes.All.Contains(evt.Trim().ToLowerInvariant()))
            {
                return Result.Failure<Guid>(Error.Validation("Webhook.InvalidEvent", $"Tipo de evento inválido: {evt}"));
            }
        }

        var subscription = WebhookSubscription.Create(
            tenantId,
            request.Url,
            request.Secret,
            request.Events);

        await repository.AddAsync(subscription, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(subscription.Id);
    }
}

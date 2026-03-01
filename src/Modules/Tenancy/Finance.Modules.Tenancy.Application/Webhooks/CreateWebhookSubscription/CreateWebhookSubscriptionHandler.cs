using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.Abstractions.Webhooks;
using Finance.Modules.Tenancy.Domain.Webhooks;

namespace Finance.Modules.Tenancy.Application.Webhooks.CreateWebhookSubscription;

internal sealed class CreateWebhookSubscriptionHandler(
    IWebhookSubscriptionRepository repository,
    ICurrentTenant currentTenant,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateWebhookSubscriptionCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateWebhookSubscriptionCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        string? invalidEvent = request.Events
            .FirstOrDefault(evt => !WebhookEventTypes.All.Contains(evt.Trim().ToLowerInvariant()));
        if (invalidEvent is not null)
        {
            return Result.Failure<Guid>(Error.Validation("Webhook.InvalidEvent", $"Tipo de evento inválido: {invalidEvent}"));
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

using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Webhooks.DeleteWebhookSubscription;

internal sealed class DeleteWebhookSubscriptionHandler(
    IWebhookSubscriptionRepository repository,
    ICurrentTenant currentTenant,
    IUnitOfWork unitOfWork) : ICommandHandler<DeleteWebhookSubscriptionCommand>
{
    public async Task<Result> Handle(DeleteWebhookSubscriptionCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        WebhookSubscription? subscription = await repository.FindByIdAsync(tenantId, request.Id, cancellationToken).ConfigureAwait(false);

        if (subscription is null)
        {
            return Result.Failure(Error.NotFound("Webhook.NotFound", "Inscrição não encontrada."));
        }

        subscription.Deactivate();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}

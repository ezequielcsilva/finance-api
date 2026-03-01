using System.Security.Cryptography;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.Abstractions.Webhooks;
using Finance.Modules.Tenancy.Domain.Webhooks;

namespace Finance.Modules.Tenancy.Application.Webhooks.RotateWebhookSecret;

internal sealed class RotateWebhookSecretHandler(
    IWebhookSubscriptionRepository repository,
    ICurrentTenant currentTenant,
    IUnitOfWork unitOfWork) : ICommandHandler<RotateWebhookSecretCommand, RotateWebhookSecretResult>
{
    public async Task<Result<RotateWebhookSecretResult>> Handle(
        RotateWebhookSecretCommand request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        WebhookSubscription? subscription = await repository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (subscription is null)
        {
            return Result.Failure<RotateWebhookSecretResult>(Error.NotFound("WebhookSubscription.NotFound", "Webhook subscription not found"));
        }

        if (!subscription.IsActive)
        {
            return Result.Failure<RotateWebhookSecretResult>(Error.Validation("WebhookSubscription.Inactive", "Cannot rotate secret for an inactive subscription"));
        }

        string newSecret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

        subscription.RotateSecret(newSecret);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new RotateWebhookSecretResult(newSecret));
    }
}

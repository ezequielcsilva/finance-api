using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Application.Subscriptions;
using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Subscriptions.UpgradeSubscriptionPlan;

internal sealed class UpgradeSubscriptionPlanHandler(
    ISubscriptionRepository subscriptionRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<UpgradeSubscriptionPlanCommand>
{
    public async Task<Result> Handle(UpgradeSubscriptionPlanCommand request, CancellationToken cancellationToken)
    {
        Subscription? subscription = await subscriptionRepository.GetActiveByTenantIdAsync(request.TenantId, cancellationToken).ConfigureAwait(false);
        if (subscription is null)
        {
            return Result.Failure(Error.NotFound("Subscription.NotFound", "Assinatura ativa não encontrada para o tenant."));
        }

        subscription.UpgradePlan(request.NewPlan);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}

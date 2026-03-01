using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Domain.Subscriptions;

namespace Finance.Modules.Tenancy.Application.Subscriptions.UpgradeSubscriptionPlan;

internal sealed class UpgradeSubscriptionPlanHandler(
    ISubscriptionRepository subscriptionRepository,
    IPlanRepository planRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<UpgradeSubscriptionPlanCommand>
{
    public async Task<Result> Handle(UpgradeSubscriptionPlanCommand request, CancellationToken cancellationToken)
    {
        Plan? plan = await planRepository.GetByCodeAsync(request.TargetPlanCode, cancellationToken);
        if (plan is null || !plan.IsActive)
        {
            return Result.Failure(Error.Validation("Plan.Invalid", "Plano inválido ou inativo."));
        }

        Subscription? subscription = await subscriptionRepository.GetActiveByTenantIdAsync(request.TenantId, cancellationToken);
        if (subscription is null)
        {
            return Result.Failure(Error.NotFound("Subscription.NotFound", "Assinatura ativa não encontrada para o tenant."));
        }

        subscription.UpgradePlan(plan.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

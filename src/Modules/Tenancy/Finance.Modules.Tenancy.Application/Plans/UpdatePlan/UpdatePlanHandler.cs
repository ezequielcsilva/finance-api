using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;

namespace Finance.Modules.Tenancy.Application.Plans.UpdatePlan;

internal sealed class UpdatePlanHandler(
    IPlanRepository planRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdatePlanCommand>
{
    public async Task<Result> Handle(UpdatePlanCommand request, CancellationToken cancellationToken)
    {
        Domain.Plans.Plan? plan = await planRepository.GetByIdAsync(request.PlanId, cancellationToken);
        if (plan is null)
        {
            return Result.Failure(PlanErrors.NotFound(request.PlanId));
        }

        plan.Update(request.Name, request.IsActive);
        if (request.StripeProductId is not null || request.StripePriceId is not null)
        {
            plan.UpdateStripeIds(request.StripeProductId, request.StripePriceId);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;

namespace Finance.Modules.Cash.Application.RecurringRules.DeleteRecurringRule;


public sealed class DeleteRecurringRuleHandler(
    IRecurringRuleRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant) : ICommandHandler<DeleteRecurringRuleCommand>
{
    public async Task<Result> Handle(DeleteRecurringRuleCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        Domain.Recurring.RecurringRule? rule = await repository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (rule is null)
        {
            return Result.Failure(Error.NotFound("RecurringRule.NotFound", "Recurring rule not found"));
        }

        rule.Deactivate();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

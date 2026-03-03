using Finance.Common.Application.Clock;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Recurring;

namespace Finance.Modules.Cash.Application.RecurringRules.UpdateRecurringRule;

public sealed class UpdateRecurringRuleHandler(
    IRecurringRuleRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateRecurringRuleCommand>
{

    public async Task<Result> Handle(UpdateRecurringRuleCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        RecurringRule? rule = await repository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (rule is null)
        {
            return Result.Failure(Error.NotFound("RecurringRule.NotFound", "Recurring rule not found"));
        }

        try
        {
            rule.Update(
                dateTimeProvider.UtcNow,
                request.Amount,
                request.Description,
                request.Frequency,
                request.EndDateUtc,
                request.DayOfWeek,
                request.DayOfMonth,
                request.MonthOfYear,
                request.CategoryId,
                request.Notes,
                request.IsActive);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(Error.Validation("RecurringRule.Validation", ex.Message));
        }
    }
}

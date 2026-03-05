using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.RecurringRules.GetRecurringRules;
using Finance.Modules.Cash.Domain.Recurring;

namespace Finance.Modules.Cash.Application.RecurringRules.GetRecurringRule;

internal sealed class GetRecurringRuleHandler(
    IRecurringRuleRepository repository,
    ICurrentTenant currentTenant) : IQueryHandler<GetRecurringRuleQuery, RecurringRuleDto?>
{
    public async Task<Result<RecurringRuleDto?>> Handle(GetRecurringRuleQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        RecurringRule? rule = await repository.FindByIdAsync(tenantId, request.RuleId, cancellationToken);

        if (rule is null)
        {
            return Result.Success<RecurringRuleDto?>(null);
        }

        RecurringRuleDto dto = new(
            rule.Id,
            rule.AccountId,
            rule.CreditCardId,
            rule.Amount,
            rule.Description,
            (int)rule.Frequency,
            rule.StartDateUtc,
            rule.EndDateUtc,
            rule.DayOfWeek,
            rule.DayOfMonth,
            rule.MonthOfYear,
            rule.CategoryId,
            rule.Notes,
            rule.IsActive,
            rule.NextOccurrenceUtc);

        return Result.Success<RecurringRuleDto?>(dto);
    }
}

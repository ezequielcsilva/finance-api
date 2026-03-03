using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Domain.Recurring;

namespace Finance.Modules.Cash.Application.RecurringRules.GetRecurringRules;

public sealed class GetRecurringRulesHandler(
    IRecurringRuleRepository repository,
    ICurrentTenant currentTenant) : IQueryHandler<GetRecurringRulesQuery, IReadOnlyList<RecurringRuleDto>>
{
    public async Task<Result<IReadOnlyList<RecurringRuleDto>>> Handle(GetRecurringRulesQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        IReadOnlyList<RecurringRule> rules = await repository.GetByTenantAsync(
            tenantId,
            request.AccountId,
            request.CreditCardId,
            request.IncludeInactive ?? false,
            cancellationToken);

        var dtos = rules.Select(r => new RecurringRuleDto(
            r.Id,
            r.AccountId,
            r.CreditCardId,
            r.Amount,
            r.Description,
            (int)r.Frequency,
            r.StartDateUtc,
            r.EndDateUtc,
            r.DayOfWeek,
            r.DayOfMonth,
            r.MonthOfYear,
            r.CategoryId,
            r.Notes,
            r.IsActive,
            r.NextOccurrenceUtc)).ToList();

        return Result.Success<IReadOnlyList<RecurringRuleDto>>(dtos);
    }
}

using Finance.Modules.Cash.Application.RecurringRules;
using Finance.Modules.Cash.Domain.Recurring;
using Finance.Modules.Cash.IntegrationEvents;

namespace Finance.Modules.Cash.Infrastructure.Recurring;

internal sealed class RecurringRuleProjectionReader(IRecurringRuleRepository repository) : IRecurringRuleProjectionReader
{
    public async Task<(decimal Obligations, decimal PlannedIncomes)> GetProjectedAmountsAsync(
        Guid tenantId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<RecurringRule> rules = await repository.GetActiveForProjectionAsync(tenantId, cancellationToken);

        decimal obligations = 0m;
        decimal plannedIncomes = 0m;

        var rangeStart = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var rangeEnd = to.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        foreach (RecurringRule rule in rules)
        {
            foreach (DateTime occurrence in rule.GetOccurrenceDatesInRange(rangeStart, rangeEnd))
            {
                if (rule.Amount < 0)
                {
                    obligations += Math.Abs(rule.Amount);
                }
                else
                {
                    plannedIncomes += rule.Amount;
                }
            }
        }

        return (obligations, plannedIncomes);
    }
}

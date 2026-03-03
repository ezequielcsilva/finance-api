using Finance.Modules.Cash.Application.RecurringRules;
using Finance.Modules.Cash.Domain.Recurring;
using Finance.Modules.Cash.IntegrationEvents;

namespace Finance.Modules.Cash.Infrastructure.Recurring;

internal sealed class RecurringOccurrenceReader(IRecurringRuleRepository repository) : IRecurringOccurrenceReader
{
    public async Task<IReadOnlyList<RecurringOccurrenceDto>> GetPlannedOccurrencesAsync(
        Guid tenantId,
        Guid? accountId,
        Guid? creditCardId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<RecurringRule> rules = await repository.GetByTenantAsync(
            tenantId, accountId, creditCardId, includeInactive: false, cancellationToken);

        var rangeStart = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var rangeEnd = to.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        List<RecurringOccurrenceDto> result = [];

        foreach (RecurringRule rule in rules)
        {
            foreach (DateTime occurrence in rule.GetOccurrenceDatesInRange(rangeStart, rangeEnd))
            {
                result.Add(new RecurringOccurrenceDto(
                    rule.Id,
                    rule.AccountId,
                    rule.CreditCardId,
                    rule.Amount,
                    rule.Description,
                    occurrence,
                    rule.NextOccurrenceUtc,
                    rule.CategoryId,
                    rule.Notes));
            }
        }

        return result;
    }
}

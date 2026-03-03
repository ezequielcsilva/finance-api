using Finance.Modules.Cash.Domain.Recurring;

namespace Finance.Modules.Cash.Application.RecurringRules.GetRecurringRules;

public sealed record RecurringRuleDto(
    Guid Id,
    Guid? AccountId,
    Guid? CreditCardId,
    decimal Amount,
    string Description,
    int Frequency,
    DateTime StartDateUtc,
    DateTime? EndDateUtc,
    int? DayOfWeek,
    int? DayOfMonth,
    int? MonthOfYear,
    Guid? CategoryId,
    string? Notes,
    bool IsActive,
    DateTime NextOccurrenceUtc);

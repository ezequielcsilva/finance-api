using Finance.Common.Application.Messaging;
using Finance.Modules.Cash.Domain.Recurring;

namespace Finance.Modules.Cash.Application.RecurringRules.CreateRecurringRule;

public sealed record CreateRecurringRuleCommand(
    Guid? AccountId,
    Guid? CreditCardId,
    decimal Amount,
    string Description,
    RecurrenceFrequency Frequency,
    DateTime StartDateUtc,
    DateTime? EndDateUtc = null,
    int? DayOfWeek = null,
    int? DayOfMonth = null,
    int? MonthOfYear = null,
    Guid? CategoryId = null,
    string? Notes = null) : ICommand<Guid>;

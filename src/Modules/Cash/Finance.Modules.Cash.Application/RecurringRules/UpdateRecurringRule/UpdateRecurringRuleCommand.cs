using Finance.Common.Application.Messaging;
using Finance.Modules.Cash.Domain.Recurring;

namespace Finance.Modules.Cash.Application.RecurringRules.UpdateRecurringRule;

public sealed record UpdateRecurringRuleCommand(
    Guid Id,
    decimal? Amount = null,
    string? Description = null,
    RecurrenceFrequency? Frequency = null,
    DateTime? EndDateUtc = null,
    int? DayOfWeek = null,
    int? DayOfMonth = null,
    int? MonthOfYear = null,
    Guid? CategoryId = null,
    string? Notes = null,
    bool? IsActive = null) : ICommand;

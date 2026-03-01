using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.RecurringRules.DeleteRecurringRule;

public sealed record DeleteRecurringRuleCommand(Guid Id) : ICommand;

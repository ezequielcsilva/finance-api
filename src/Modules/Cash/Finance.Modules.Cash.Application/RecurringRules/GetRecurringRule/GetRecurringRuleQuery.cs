using Finance.Common.Application.Messaging;
using Finance.Modules.Cash.Application.RecurringRules.GetRecurringRules;

namespace Finance.Modules.Cash.Application.RecurringRules.GetRecurringRule;

public sealed record GetRecurringRuleQuery(Guid RuleId) : IQuery<RecurringRuleDto?>;

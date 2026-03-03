using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.RecurringRules.GetRecurringRules;

public sealed record GetRecurringRulesQuery(Guid? AccountId = null, Guid? CreditCardId = null, bool? IncludeInactive = null)
    : IQuery<IReadOnlyList<RecurringRuleDto>>;

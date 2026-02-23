using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Domain.Goals;

public sealed record GoalDeletedDomainEvent(Goal Goal, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;

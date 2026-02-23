using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Domain.Bills;

public sealed record BillCreatedDomainEvent(Bill Bill, Guid? InitiatorUserId = null) : DomainEvent, IInitiatorDomainEvent;

public sealed record BillUpdatedDomainEvent(Bill Bill, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;

public sealed record BillDeletedDomainEvent(Bill Bill, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;

using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Domain.Bills;

public sealed record BillCreatedDomainEvent(Bill Bill) : DomainEvent;

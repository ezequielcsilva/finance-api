using Finance.Common.Domain;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Domain.Bills;

public sealed record BillCreatedDomainEvent(Bill Bill) : DomainEvent;

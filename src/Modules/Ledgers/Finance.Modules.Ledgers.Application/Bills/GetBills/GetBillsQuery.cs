using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Bills.GetBills;

public sealed record GetBillsQuery(Guid? LedgerId = null) : IQuery<IReadOnlyList<BillResponse>>;

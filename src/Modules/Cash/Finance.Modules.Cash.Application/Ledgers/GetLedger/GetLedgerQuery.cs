using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Ledgers.GetLedger;

public sealed record GetLedgerQuery(Guid LedgerId) : IQuery<LedgerDetailDto?>;

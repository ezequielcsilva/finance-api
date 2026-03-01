using Finance.Modules.Cash.Domain.Ledgers;

namespace Finance.Modules.Cash.Application.Ledgers.GetLedgers;

public sealed record LedgerResponse(Guid Id, string Name, LedgerType Type);

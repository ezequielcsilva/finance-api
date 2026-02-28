using Finance.Modules.Ledgers.Domain.Ledgers;

namespace Finance.Modules.Ledgers.Application.Ledgers.GetLedgers;

public sealed record LedgerResponse(Guid Id, string Name, LedgerType Type);

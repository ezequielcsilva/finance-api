using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Ledgers.GetLedgers;

public sealed record LedgerResponse(Guid Id, string Name, LedgerType Type);

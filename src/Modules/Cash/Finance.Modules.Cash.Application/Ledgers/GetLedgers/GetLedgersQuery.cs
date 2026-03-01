using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Ledgers.GetLedgers;

public sealed record GetLedgersQuery : IQuery<IReadOnlyList<LedgerResponse>>;

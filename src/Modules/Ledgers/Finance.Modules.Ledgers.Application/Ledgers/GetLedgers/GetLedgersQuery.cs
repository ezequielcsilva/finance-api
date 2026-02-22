using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Ledgers.GetLedgers;

public sealed record GetLedgersQuery : IQuery<IReadOnlyList<LedgerResponse>>;

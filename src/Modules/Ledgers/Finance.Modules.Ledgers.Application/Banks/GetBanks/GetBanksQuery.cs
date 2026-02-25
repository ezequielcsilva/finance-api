using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Banks.GetBanks;

public sealed record GetBanksQuery : IQuery<IReadOnlyList<BankResponse>>;

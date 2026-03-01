using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Banks.GetBanks;

public sealed record GetBanksQuery : IQuery<IReadOnlyList<BankResponse>>;

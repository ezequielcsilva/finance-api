using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Accounts.GetAccounts;

public sealed record GetAccountsQuery(Guid? LedgerId = null) : IQuery<IReadOnlyList<AccountWithBalanceDto>>;

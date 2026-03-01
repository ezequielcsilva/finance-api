using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Accounts.GetAccounts;

public sealed record GetAccountsQuery(Guid? LedgerId = null, bool IncludePockets = false) : IQuery<IReadOnlyList<AccountWithBalanceDto>>;

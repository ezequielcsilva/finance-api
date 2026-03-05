using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Accounts.GetAccount;

public sealed record GetAccountQuery(Guid AccountId) : IQuery<AccountDetailDto?>;

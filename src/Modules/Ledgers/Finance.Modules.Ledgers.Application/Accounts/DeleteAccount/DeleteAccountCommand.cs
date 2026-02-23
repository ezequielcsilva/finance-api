using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Accounts.DeleteAccount;

public sealed record DeleteAccountCommand(Guid AccountId) : ICommand;

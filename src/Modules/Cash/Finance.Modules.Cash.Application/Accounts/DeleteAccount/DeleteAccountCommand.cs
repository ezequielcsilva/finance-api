using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Accounts.DeleteAccount;

public sealed record DeleteAccountCommand(Guid Id) : ICommand;

using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Accounts.CreateAccount;

public sealed record CreateAccountCommand(Guid LedgerId, string Name, string AccountNumber) : ICommand<Guid>;

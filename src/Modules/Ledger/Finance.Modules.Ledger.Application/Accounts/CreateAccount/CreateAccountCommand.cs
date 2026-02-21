using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Accounts.CreateAccount;

public sealed record CreateAccountCommand(Guid LedgerId, string Name, string AccountNumber) : ICommand<Guid>;

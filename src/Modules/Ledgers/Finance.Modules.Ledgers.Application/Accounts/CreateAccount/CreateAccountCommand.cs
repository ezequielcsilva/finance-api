using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Accounts.CreateAccount;

public sealed record CreateAccountCommand(
    Guid LedgerId,
    string Name,
    string AccountNumber,
    Guid? BankId = null,
    string? Agency = null,
    decimal? InitialBalance = null) : ICommand<Guid>;

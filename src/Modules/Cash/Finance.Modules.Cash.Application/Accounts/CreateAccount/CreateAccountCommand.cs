using Finance.Common.Application.Messaging;
using Finance.Modules.Cash.Domain.Accounts;

namespace Finance.Modules.Cash.Application.Accounts.CreateAccount;

public sealed record CreateAccountCommand(
    Guid LedgerId,
    string Name,
    string AccountNumber,
    AccountType AccountType = AccountType.Checking,
    Guid? BankId = null,
    string? Agency = null,
    decimal? InitialBalance = null) : ICommand<Guid>;

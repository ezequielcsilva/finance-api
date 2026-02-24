using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Accounts.CreateAccount;

public sealed record CreateAccountCommand(
    Guid LedgerId,
    string Name,
    string AccountNumber,
    string? Bank = null,
    string? Agency = null,
    decimal? InitialBalance = null) : ICommand<Guid>;

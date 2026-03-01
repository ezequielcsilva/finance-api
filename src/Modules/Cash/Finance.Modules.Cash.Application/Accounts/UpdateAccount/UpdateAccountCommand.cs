using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Accounts.UpdateAccount;

public sealed record UpdateAccountCommand(
    Guid Id,
    string? Name,
    string? AccountNumber,
    Guid? BankId,
    string? Agency,
    string? Color,
    string? Icon,
    string? CurrencyCode) : ICommand;

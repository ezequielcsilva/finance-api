using Finance.Modules.Cash.Domain.Accounts;

namespace Finance.Modules.Cash.Application.Accounts.GetAccounts;

public sealed record AccountWithBalanceDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    string AccountNumber,
    Guid? BankId,
    string? Bank,
    string? Agency,
    AccountType AccountType,
    decimal Balance);

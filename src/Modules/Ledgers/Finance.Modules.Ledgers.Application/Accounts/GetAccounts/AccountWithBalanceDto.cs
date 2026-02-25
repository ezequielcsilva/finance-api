using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Accounts.GetAccounts;

public sealed record AccountWithBalanceDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    string AccountNumber,
    Guid? BankId,
    string? Bank,
    string? Agency,
    AccountType AccountType,
    decimal Balance,
    int? ClosingDay,
    int? DueDay,
    decimal? CreditLimit);

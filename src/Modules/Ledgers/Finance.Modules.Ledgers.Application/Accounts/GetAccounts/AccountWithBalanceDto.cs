using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Accounts.GetAccounts;

public sealed record AccountWithBalanceDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    string AccountNumber,
    AccountType AccountType,
    decimal Balance,
    int? ClosingDay,
    int? DueDay,
    decimal? CreditLimit);

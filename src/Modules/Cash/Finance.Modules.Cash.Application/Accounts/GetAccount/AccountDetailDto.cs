using Finance.Modules.Cash.Domain.Accounts;

namespace Finance.Modules.Cash.Application.Accounts.GetAccount;

public sealed record AccountDetailDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    string AccountNumber,
    Guid? BankId,
    string? Bank,
    string? Agency,
    AccountType AccountType,
    decimal Balance,
    string? Color,
    string? Icon,
    string CurrencyCode,
    bool IsArchived,
    DateTime CreatedAtUtc);

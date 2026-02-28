using Finance.Common.Application.Messaging;
using Finance.Modules.Ledgers.Domain.Accounts;

namespace Finance.Modules.Ledgers.Application.Accounts.CreateAccount;

/// <summary>
/// Unified command for creating accounts of any type: 0=Checking, 1=CreditCard, 2=Savings, 3=Investment.
/// When accountType=CreditCard, closingDay, dueDay and paymentAccountId are required.
/// </summary>
public sealed record CreateAccountCommand(
    Guid LedgerId,
    string Name,
    string AccountNumber,
    AccountType AccountType = AccountType.Checking,
    Guid? BankId = null,
    string? Agency = null,
    decimal? InitialBalance = null,
    int? ClosingDay = null,
    int? DueDay = null,
    Guid? PaymentAccountId = null,
    decimal? CreditLimit = null) : ICommand<Guid>;

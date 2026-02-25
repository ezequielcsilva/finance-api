using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Application.Accounts.CreateCreditCardAccount;

public sealed record CreateCreditCardAccountCommand(
    Guid LedgerId,
    string Name,
    string AccountNumber,
    int ClosingDay,
    int DueDay,
    Guid PaymentAccountId,
    decimal? CreditLimit = null,
    Guid? BankId = null,
    string? Agency = null) : ICommand<Guid>;

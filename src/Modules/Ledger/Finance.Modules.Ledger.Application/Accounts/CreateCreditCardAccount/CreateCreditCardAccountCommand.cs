using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Accounts.CreateCreditCardAccount;

public sealed record CreateCreditCardAccountCommand(
    Guid LedgerId,
    string Name,
    string AccountNumber,
    int ClosingDay,
    int DueDay,
    Guid PaymentAccountId,
    decimal? CreditLimit = null) : ICommand<Guid>;

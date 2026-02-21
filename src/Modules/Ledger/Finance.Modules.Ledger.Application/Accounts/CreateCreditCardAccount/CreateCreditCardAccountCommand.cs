using Finance.Common.Domain;
using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;

namespace Finance.Modules.Ledger.Application.Accounts.CreateCreditCardAccount;

public sealed record CreateCreditCardAccountCommand(
    Guid LedgerId,
    string Name,
    string AccountNumber,
    int ClosingDay,
    int DueDay,
    Guid PaymentAccountId,
    decimal? CreditLimit = null) : ICommand<Guid>;

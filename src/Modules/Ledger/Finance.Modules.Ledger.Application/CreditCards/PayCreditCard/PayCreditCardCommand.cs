using Finance.Common.Domain;
using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;

namespace Finance.Modules.Ledger.Application.CreditCards.PayCreditCard;

public sealed record PayCreditCardCommand(Guid CreditCardAccountId, decimal Amount, DateTime OccurredAtUtc, string Description) : ICommand<Guid>;

using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Application.CreditCards.PayCreditCard;

public sealed record PayCreditCardCommand(
    Guid CreditCardAccountId,
    decimal Amount,
    DateTime OccurredAtUtc,
    string Description,
    DateOnly? StatementDueDate = null) : ICommand<Guid>;

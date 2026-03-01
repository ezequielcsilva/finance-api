using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.CreditCards.Application.Payments.PayCreditCard;

public sealed record PayCreditCardCommand(
    Guid CreditCardAccountId,
    Guid PaymentAccountId,
    decimal Amount,
    DateTime OccurredAtUtc,
    string? Description,
    string? IdempotencyKey) : ICommand<Guid>;

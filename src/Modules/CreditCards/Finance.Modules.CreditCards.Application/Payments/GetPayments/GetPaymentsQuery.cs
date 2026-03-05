using Finance.Common.Application.Messaging;

namespace Finance.Modules.CreditCards.Application.Payments.GetPayments;

public sealed record GetPaymentsQuery(
    Guid CardId,
    DateOnly? From,
    DateOnly? To,
    Guid? StatementId) : IQuery<IReadOnlyList<PaymentDto>>;

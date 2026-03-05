namespace Finance.Modules.CreditCards.Application.Payments.GetPayments;

public sealed record PaymentDto(
    Guid Id,
    Guid StatementId,
    decimal Amount,
    DateTime OccurredAtUtc,
    string? Description);

using Finance.Modules.Receivables.Domain.Receivables;

namespace Finance.Modules.Receivables.Application.Receivables.GetReceivables;

public sealed record ReceivableResponse(
    Guid Id,
    Guid LedgerId,
    Guid CustomerId,
    string CustomerName,
    string Description,
    decimal Amount,
    DateOnly DueDate,
    DateTime IssuedAtUtc,
    ReceivableStatus Status,
    decimal PaidAmount,
    DateTime? ClosedAtUtc);

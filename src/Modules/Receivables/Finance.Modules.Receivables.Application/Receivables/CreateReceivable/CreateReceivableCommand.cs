using Finance.Common.Application.Messaging;

namespace Finance.Modules.Receivables.Application.Receivables.CreateReceivable;

public sealed record CreateReceivableCommand(
    Guid LedgerId,
    Guid CustomerId,
    string Description,
    decimal Amount,
    DateOnly DueDate,
    DateTime IssuedAtUtc) : ICommand<Guid>;

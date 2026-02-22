using Finance.Common.Application.Messaging;
using Finance.Modules.Receivables.Domain.Receivables;

namespace Finance.Modules.Receivables.Application.Receivables.GetReceivables;

public sealed record GetReceivablesQuery(
    Guid? LedgerId = null,
    ReceivableStatus? Status = null,
    DateOnly? DueFrom = null,
    DateOnly? DueTo = null) : IQuery<IReadOnlyList<ReceivableResponse>>;

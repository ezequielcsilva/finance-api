using Finance.Common.Application.Messaging;

namespace Finance.Modules.Receivables.Application.Receivables.GetReceivablesAging;

public sealed record GetReceivablesAgingQuery(
    Guid? LedgerId = null,
    DateOnly? AsOf = null) : IQuery<ReceivablesAgingResponse>;

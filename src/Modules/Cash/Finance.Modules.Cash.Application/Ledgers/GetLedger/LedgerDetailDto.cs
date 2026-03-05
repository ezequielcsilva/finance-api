using Finance.Modules.Cash.Domain.Ledgers;

namespace Finance.Modules.Cash.Application.Ledgers.GetLedger;

public sealed record LedgerDetailDto(
    Guid Id,
    string Name,
    LedgerType Type,
    Guid? BusinessEntityId,
    DateTime CreatedAtUtc);

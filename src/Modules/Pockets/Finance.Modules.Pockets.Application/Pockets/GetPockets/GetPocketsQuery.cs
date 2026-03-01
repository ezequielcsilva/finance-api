using Finance.Common.Application.Messaging;

namespace Finance.Modules.Pockets.Application.Pockets.GetPockets;

public sealed record GetPocketsQuery(Guid? LedgerId = null) : IQuery<IReadOnlyList<PocketDto>>;

public sealed record PocketDto(
    Guid Id,
    Guid LedgerId,
    Guid AccountId,
    string Name,
    string? Description,
    string? Color,
    string? Icon,
    decimal? TargetAmount,
    DateOnly? TargetDate,
    bool IsActive,
    bool IsArchived,
    decimal Balance,
    DateTime CreatedAtUtc);

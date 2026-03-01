using Finance.Common.Application.Messaging;

namespace Finance.Modules.Pockets.Application.Pockets.UpdatePocket;

public sealed record UpdatePocketCommand(
    Guid Id,
    string? Name,
    string? Description,
    string? Color,
    string? Icon,
    decimal? TargetAmount,
    DateOnly? TargetDate) : ICommand;

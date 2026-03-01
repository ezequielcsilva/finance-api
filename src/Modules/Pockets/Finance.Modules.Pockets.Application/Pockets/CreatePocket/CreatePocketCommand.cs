using Finance.Common.Application.Messaging;

namespace Finance.Modules.Pockets.Application.Pockets.CreatePocket;

public sealed record CreatePocketCommand(
    Guid LedgerId,
    Guid FundingAccountId,
    string Name,
    string? Description = null,
    string? Color = null,
    string? Icon = null,
    decimal? TargetAmount = null,
    DateOnly? TargetDate = null) : ICommand<CreatePocketResult>;

public sealed record CreatePocketResult(Guid PocketId, Guid AccountId);

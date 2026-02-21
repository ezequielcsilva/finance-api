using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledger.Application.Goals.CreateGoal;

public sealed record CreateGoalCommand(
    Guid LedgerId,
    string Name,
    decimal MonthlyContribution,
    decimal? TargetAmount = null,
    DateOnly? TargetDate = null,
    bool IsActive = true) : ICommand<Guid>;

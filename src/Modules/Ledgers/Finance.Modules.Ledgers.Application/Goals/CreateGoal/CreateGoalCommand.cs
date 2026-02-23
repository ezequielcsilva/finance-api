using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Goals.CreateGoal;

public sealed record CreateGoalCommand(
    Guid LedgerId,
    string Name,
    decimal MonthlyContribution,
    decimal? TargetAmount = null,
    DateOnly? TargetDate = null,
    bool IsActive = true,
    Guid? ReserveAccountId = null,
    int? DayOfMonth = null) : ICommand<Guid>;

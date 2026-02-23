using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Goals.UpdateGoal;

public sealed record UpdateGoalCommand(
    Guid GoalId,
    string? Name = null,
    decimal? MonthlyContribution = null,
    decimal? TargetAmount = null,
    DateOnly? TargetDate = null,
    bool? IsActive = null,
    Guid? ReserveAccountId = null,
    int? DayOfMonth = null) : ICommand;

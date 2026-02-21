using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;

namespace Finance.Modules.Ledger.Application.Goals.UpdateGoal;

public sealed record UpdateGoalCommand(
    Guid GoalId,
    string? Name = null,
    decimal? MonthlyContribution = null,
    decimal? TargetAmount = null,
    DateOnly? TargetDate = null,
    bool? IsActive = null) : ICommand;

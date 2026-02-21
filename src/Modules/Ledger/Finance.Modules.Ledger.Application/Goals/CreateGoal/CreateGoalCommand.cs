using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;

namespace Finance.Modules.Ledger.Application.Goals.CreateGoal;

public sealed record CreateGoalCommand(
    Guid LedgerId,
    string Name,
    decimal MonthlyContribution,
    decimal? TargetAmount = null,
    DateOnly? TargetDate = null,
    bool IsActive = true) : ICommand<Guid>;

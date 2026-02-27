namespace Finance.Modules.Ledgers.Application.Goals.GetGoals;

public sealed record GetGoalsResponse(IReadOnlyList<GoalDto> Goals);

public sealed record GoalDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    decimal MonthlyContribution,
    decimal? TargetAmount,
    DateOnly? TargetDate,
    bool IsActive,
    Guid? ReserveAccountId,
    int? DayOfMonth,
    decimal CurrentAmount);

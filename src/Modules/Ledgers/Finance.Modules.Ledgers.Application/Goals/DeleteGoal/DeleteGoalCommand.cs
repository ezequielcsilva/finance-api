using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Goals.DeleteGoal;

public sealed record DeleteGoalCommand(Guid GoalId) : ICommand;

using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Goals.UpdateGoal;

public interface IUpdateGoalHandler
{
    Task<Result> Handle(UpdateGoalCommand command, CancellationToken cancellationToken = default);
}

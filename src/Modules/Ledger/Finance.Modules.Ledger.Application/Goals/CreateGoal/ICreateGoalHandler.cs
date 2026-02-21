using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Goals.CreateGoal;

public interface ICreateGoalHandler
{
    Task<Result<Guid>> Handle(CreateGoalCommand command, CancellationToken cancellationToken = default);
}

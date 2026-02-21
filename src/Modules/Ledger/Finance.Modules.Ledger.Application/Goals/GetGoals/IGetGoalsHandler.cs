using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Goals.GetGoals;

public interface IGetGoalsHandler
{
    Task<Result<GetGoalsResponse>> Handle(GetGoalsQuery query, CancellationToken cancellationToken = default);
}

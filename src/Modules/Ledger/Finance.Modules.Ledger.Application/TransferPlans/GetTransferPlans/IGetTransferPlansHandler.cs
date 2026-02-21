using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.TransferPlans.GetTransferPlans;

public interface IGetTransferPlansHandler
{
    Task<Result<IReadOnlyList<TransferPlanResponse>>> Handle(GetTransferPlansQuery query, CancellationToken cancellationToken = default);
}

using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.TransferPlans.CreateTransferPlan;

public interface ICreateTransferPlanHandler
{
    Task<Result<Guid>> Handle(CreateTransferPlanCommand command, CancellationToken cancellationToken = default);
}

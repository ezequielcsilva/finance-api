using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledger.Application.TransferPlans.GetTransferPlans;

public sealed record GetTransferPlansQuery : IQuery<IReadOnlyList<TransferPlanResponse>>;

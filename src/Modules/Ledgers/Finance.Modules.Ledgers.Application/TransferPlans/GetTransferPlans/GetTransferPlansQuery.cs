using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.TransferPlans.GetTransferPlans;

public sealed record GetTransferPlansQuery : IQuery<IReadOnlyList<TransferPlanResponse>>;

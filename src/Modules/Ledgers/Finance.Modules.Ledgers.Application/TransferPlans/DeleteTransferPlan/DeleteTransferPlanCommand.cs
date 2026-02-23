using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.TransferPlans.DeleteTransferPlan;

public sealed record DeleteTransferPlanCommand(Guid TransferPlanId) : ICommand;

using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.TransferPlans.UpdateTransferPlan;

public sealed record UpdateTransferPlanCommand(
    Guid TransferPlanId,
    int? DayOfMonth = null,
    string? AmountType = null,
    decimal? FixedAmount = null,
    bool? IsEnabled = null) : ICommand;

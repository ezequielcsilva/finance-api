using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Application.TransferPlans.CreateTransferPlan;

public sealed record CreateTransferPlanCommand(
    Guid FromLedgerId,
    Guid ToLedgerId,
    string RuleType,
    int DayOfMonth,
    string AmountType,
    decimal FixedAmount,
    string TransferKind,
    bool IsEnabled = true) : ICommand<Guid>;

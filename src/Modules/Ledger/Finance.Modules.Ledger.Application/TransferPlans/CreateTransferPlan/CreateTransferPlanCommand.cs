using Finance.Common.Domain;
using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;

namespace Finance.Modules.Ledger.Application.TransferPlans.CreateTransferPlan;

public sealed record CreateTransferPlanCommand(
    Guid FromLedgerId,
    Guid ToLedgerId,
    string RuleType,
    int DayOfMonth,
    string AmountType,
    decimal FixedAmount,
    string TransferKind,
    bool IsEnabled = true) : ICommand<Guid>;

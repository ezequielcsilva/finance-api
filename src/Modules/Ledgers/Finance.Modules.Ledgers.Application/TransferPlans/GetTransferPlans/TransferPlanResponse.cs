namespace Finance.Modules.Ledgers.Application.TransferPlans.GetTransferPlans;

public sealed record TransferPlanResponse(
    Guid Id,
    Guid FromLedgerId,
    Guid ToLedgerId,
    string RuleType,
    int DayOfMonth,
    string AmountType,
    decimal FixedAmount,
    string TransferKind,
    bool IsEnabled);

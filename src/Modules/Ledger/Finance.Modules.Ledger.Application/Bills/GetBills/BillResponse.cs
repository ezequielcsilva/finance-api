using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Bills.GetBills;

public sealed record BillResponse(
    Guid Id,
    Guid LedgerId,
    string Name,
    decimal Amount,
    int DueDay,
    BillFrequency Frequency,
    string Category,
    bool IsEssential,
    Guid PaymentAccountId);

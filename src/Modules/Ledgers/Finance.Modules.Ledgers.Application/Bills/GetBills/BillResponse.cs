using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Bills.GetBills;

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

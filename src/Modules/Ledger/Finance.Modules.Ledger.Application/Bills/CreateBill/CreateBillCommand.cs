using Finance.Common.Domain;
using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Bills.CreateBill;

public sealed record CreateBillCommand(
    Guid LedgerId,
    string Name,
    decimal Amount,
    int DueDay,
    BillFrequency Frequency,
    string Category,
    bool IsEssential,
    Guid PaymentAccountId) : ICommand<Guid>;

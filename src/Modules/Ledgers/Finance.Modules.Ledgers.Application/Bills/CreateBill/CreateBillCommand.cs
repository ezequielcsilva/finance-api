using Finance.Common.Application.Messaging;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Bills.CreateBill;

public sealed record CreateBillCommand(
    Guid LedgerId,
    string Name,
    decimal Amount,
    int DueDay,
    BillFrequency Frequency,
    string Category,
    bool IsEssential,
    Guid PaymentAccountId) : ICommand<Guid>;

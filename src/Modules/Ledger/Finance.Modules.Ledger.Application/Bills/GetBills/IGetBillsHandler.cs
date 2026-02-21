using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Bills.GetBills;

public interface IGetBillsHandler
{
    Task<Result<IReadOnlyList<BillResponse>>> Handle(GetBillsQuery query, CancellationToken cancellationToken = default);
}

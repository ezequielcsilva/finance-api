using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Bills.CreateBill;

public interface ICreateBillHandler
{
    Task<Result<Guid>> Handle(CreateBillCommand command, CancellationToken cancellationToken = default);
}

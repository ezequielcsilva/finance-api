using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Bills.GetBills;

public sealed class GetBillsHandler : IQueryHandler<GetBillsQuery, IReadOnlyList<BillResponse>>
{
    private readonly IBillRepository _billRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetBillsHandler(IBillRepository billRepository, ICurrentTenant currentTenant)
    {
        _billRepository = billRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<BillResponse>>> Handle(GetBillsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Bill> bills = await _billRepository.GetByTenantAndLedgerAsync(tenantId, request.LedgerId, cancellationToken);

        var response = bills
            .Select(b => new BillResponse(
                b.Id,
                b.LedgerId,
                b.Name,
                b.Amount,
                b.DueDay,
                b.Frequency,
                b.Category,
                b.IsEssential,
                b.PaymentAccountId))
            .ToList();

        return Result.Success<IReadOnlyList<BillResponse>>(response);
    }
}

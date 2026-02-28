using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Products.Application.Sales.GetSales;

public sealed class GetSalesHandler : IQueryHandler<GetSalesQuery, IReadOnlyList<SaleResponse>>
{
    private readonly ISaleRepository _repository;
    private readonly ICurrentTenant _currentTenant;

    public GetSalesHandler(ISaleRepository repository, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<SaleResponse>>> Handle(GetSalesQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Domain.Sales.Sale> sales = await _repository.GetByTenantAsync(tenantId, request.FromUtc, request.ToUtc, cancellationToken).ConfigureAwait(false);

        var response = sales.Select(s => new SaleResponse(
            s.Id,
            s.CustomerId,
            s.LedgerId,
            s.OccurredAtUtc,
            (int)s.PaymentType,
            s.Notes,
            s.TotalAmount,
            s.ReceivableId,
            s.CreatedAtUtc,
            s.Items.Select(i => new SaleItemResponse(i.ProductId, i.Quantity, i.UnitPrice, i.LineTotal)).ToList())).ToList();

        return Result.Success<IReadOnlyList<SaleResponse>>(response);
    }
}

using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Products.Domain.Products;

namespace Finance.Modules.Products.Application.Products.GetProducts;

public sealed class GetProductsHandler : IQueryHandler<GetProductsQuery, IReadOnlyList<ProductResponse>>
{
    private readonly IProductRepository _repository;
    private readonly ICurrentTenant _currentTenant;

    public GetProductsHandler(IProductRepository repository, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<ProductResponse>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Product> products = await _repository.GetByTenantAsync(tenantId, cancellationToken);

        var response = products
            .Select(p => new ProductResponse(p.Id, p.Name, p.Sku, p.Price, p.StockQuantity, p.Category, p.CreatedAtUtc))
            .ToList();

        return Result.Success<IReadOnlyList<ProductResponse>>(response);
    }
}

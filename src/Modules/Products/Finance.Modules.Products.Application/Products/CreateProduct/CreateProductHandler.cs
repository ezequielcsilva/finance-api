using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Products.Application.Abstractions.Data;
using Finance.Modules.Products.Domain.Products;

namespace Finance.Modules.Products.Application.Products.CreateProduct;

public sealed class CreateProductHandler : ICommandHandler<CreateProductCommand, Guid>
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Product? existing = await _repository.FindBySkuAsync(tenantId, request.Sku, cancellationToken);
        if (existing is not null)
        {
            return Result.Failure<Guid>(Error.Conflict("Product.SkuDuplicate", "A product with this SKU already exists"));
        }

        try
        {
            var product = Product.Create(tenantId, request.Name, request.Sku, request.Price, request.StockQuantity, request.Category);
            await _repository.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(product.Id);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Product.Invalid", ex.Message));
        }
    }
}

using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Products.Application.Abstractions.Data;
using Finance.Modules.Products.Domain.Products;

namespace Finance.Modules.Products.Application.Products.UpdateProduct;

public sealed class UpdateProductHandler : ICommandHandler<UpdateProductCommand>
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public UpdateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Product? product = await _repository.FindByIdAsync(tenantId, request.ProductId, cancellationToken);
        if (product is null)
        {
            return Result.Failure(Error.NotFound("Product.NotFound", "Product not found"));
        }

        Product? duplicateSku = await _repository.FindBySkuAsync(tenantId, request.Sku, cancellationToken);
        if (duplicateSku is not null && duplicateSku.Id != request.ProductId)
        {
            return Result.Failure(Error.Conflict("Product.SkuDuplicate", "A product with this SKU already exists"));
        }

        try
        {
            product.Update(request.Name, request.Sku, request.Price, request.StockQuantity, request.Category);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(Error.Validation("Product.Invalid", ex.Message));
        }
    }
}

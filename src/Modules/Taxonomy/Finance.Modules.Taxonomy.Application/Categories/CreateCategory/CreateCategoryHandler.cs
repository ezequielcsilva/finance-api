using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Taxonomy.Application.Abstractions.Data;
using Finance.Modules.Taxonomy.Application.Categories;
using Finance.Modules.Taxonomy.Domain.Categories;

namespace Finance.Modules.Taxonomy.Application.Categories.CreateCategory;

public sealed class CreateCategoryHandler : ICommandHandler<CreateCategoryCommand, Guid>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateCategoryHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, ICurrentTenant currentTenant)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Category? existing = await _categoryRepository.FindByGroupNameAndTypeAsync(
            tenantId,
            request.Group.Trim(),
            request.Name.Trim(),
            request.Type,
            cancellationToken);

        if (existing is not null)
        {
            return Result.Failure<Guid>(new Error("Category.Duplicate", "A category with this group and name already exists", ErrorType.Conflict));
        }

        var category = Category.CreateCustom(tenantId, request.Group.Trim(), request.Name.Trim(), request.Type);
        await _categoryRepository.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(category.Id);
    }
}

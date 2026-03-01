using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Taxonomy.Application.Abstractions.Data;
using Finance.Modules.Taxonomy.Application.Categories;
using Finance.Modules.Taxonomy.Domain.Categories;

namespace Finance.Modules.Taxonomy.Application.Categories.UpdateCategory;

public sealed class UpdateCategoryHandler : ICommandHandler<UpdateCategoryCommand>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public UpdateCategoryHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, ICurrentTenant currentTenant)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Category? category = await _categoryRepository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (category is null)
        {
            return Result.Failure(Error.NotFound("Category.NotFound", "Category not found"));
        }

        if (request.IsArchived == true)
        {
            category.Archive();
        }
        else if (request.Group is not null || request.Name is not null || request.Type is not null)
        {
            string group = request.Group ?? category.Group;
            string name = request.Name ?? category.Name;
            CategoryType type = request.Type ?? category.Type;
            category.Update(group, name, type);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

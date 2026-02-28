using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Categories.UpdateCategory;

public sealed record UpdateCategoryCommand(Guid Id, string? Group, string? Name, CategoryType? Type, bool? IsArchived) : ICommand;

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

        Category? category = await _categoryRepository.FindByIdAsync(tenantId, request.Id, cancellationToken).ConfigureAwait(false);
        if (category is null)
        {
            return Result.Failure(new Error("Category.NotFound", "Category not found", ErrorType.NotFound));
        }

        try
        {
            if (request.Group is not null || request.Name is not null)
            {
                string group = request.Group ?? category.Group;
                string name = request.Name ?? category.Name;
                CategoryType type = request.Type ?? category.Type;
                category.Update(group, name, type);
            }

            if (request.IsArchived == true)
            {
                category.Archive();
            }
        }
        catch (InvalidOperationException)
        {
            return Result.Failure(new Error("Category.SystemReadOnly", "Cannot modify a system category", ErrorType.Conflict));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}

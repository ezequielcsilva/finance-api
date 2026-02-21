using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Categories;

namespace Finance.Modules.Ledger.Application.Categories.UpdateCategory;

public interface IUpdateCategoryHandler
{
    Task<Result> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken = default);
}

public sealed record UpdateCategoryCommand(Guid Id, string? Group, string? Name, bool? IsArchived) : ICommand;

public sealed class UpdateCategoryHandler : IUpdateCategoryHandler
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

    public async Task<Result> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        var category = await _categoryRepository.FindByIdAsync(tenantId, command.Id, cancellationToken);
        if (category is null)
        {
            return Result.Failure(new Error("Category.NotFound", "Category not found", ErrorType.NotFound));
        }

        try
        {
            if (command.Group is not null || command.Name is not null)
            {
                var group = command.Group ?? category.Group;
                var name = command.Name ?? category.Name;
                category.Update(group, name);
            }

            if (command.IsArchived == true)
            {
                category.Archive();
            }
        }
        catch (InvalidOperationException)
        {
            return Result.Failure(new Error("Category.SystemReadOnly", "Cannot modify a system category", ErrorType.Conflict));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

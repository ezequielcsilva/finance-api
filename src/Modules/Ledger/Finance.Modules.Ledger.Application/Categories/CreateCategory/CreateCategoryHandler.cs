using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Categories;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Categories.CreateCategory;

public interface ICreateCategoryHandler
{
    Task<Result<Guid>> Handle(CreateCategoryCommand command, CancellationToken cancellationToken = default);
}

public sealed record CreateCategoryCommand(string Group, string Name) : ICommand<Guid>;

public sealed class CreateCategoryHandler : ICreateCategoryHandler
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

    public async Task<Result<Guid>> Handle(CreateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        var existing = await _categoryRepository.FindByGroupNameAsync(
            tenantId,
            command.Group,
            command.Name,
            cancellationToken);

        if (existing is not null)
        {
            return Result.Failure<Guid>(new Error("Category.Duplicate", "A category with this group and name already exists", ErrorType.Conflict));
        }

        var category = Category.CreateCustom(tenantId, command.Group, command.Name);
        await _categoryRepository.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(category.Id);
    }
}

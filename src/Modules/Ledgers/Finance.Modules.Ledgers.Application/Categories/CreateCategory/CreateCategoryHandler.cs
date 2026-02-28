using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Categories.CreateCategory;

public sealed record CreateCategoryCommand(string Group, string Name, CategoryType Type = CategoryType.Expense) : ICommand<Guid>;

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

        Category? existing = await _categoryRepository.FindByGroupNameAsync(
            tenantId,
            request.Group,
            request.Name,
            cancellationToken).ConfigureAwait(false);

        if (existing is not null)
        {
            return Result.Failure<Guid>(new Error("Category.Duplicate", "A category with this group and name already exists", ErrorType.Conflict));
        }

        var category = Category.CreateCustom(tenantId, request.Group, request.Name, request.Type);
        await _categoryRepository.AddAsync(category, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success(category.Id);
    }
}

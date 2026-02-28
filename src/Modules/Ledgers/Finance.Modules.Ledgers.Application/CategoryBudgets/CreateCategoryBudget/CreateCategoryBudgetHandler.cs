using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.CategoryBudgets.CreateCategoryBudget;

public sealed class CreateCategoryBudgetHandler : ICommandHandler<CreateCategoryBudgetCommand, Guid>
{
    private readonly ICategoryBudgetRepository _budgetRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateCategoryBudgetHandler(
        ICategoryBudgetRepository budgetRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _budgetRepository = budgetRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateCategoryBudgetCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.Year is < 2000 or > 2100 || request.Month is < 1 or > 12)
        {
            return Result.Failure<Guid>(Error.Validation("CategoryBudget.InvalidPeriod", "Year and month must be valid"));
        }

        Category? category = await _categoryRepository.FindByIdAsync(tenantId, request.CategoryId, cancellationToken).ConfigureAwait(false);
        if (category is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Category.NotFound", "Category not found"));
        }

        CategoryBudget? existing = await _budgetRepository.FindByCategoryYearMonthAsync(
            tenantId, request.CategoryId, request.Year, request.Month, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return Result.Failure<Guid>(Error.Conflict("CategoryBudget.Exists", "Budget already exists for this category, year and month"));
        }

        var budget = CategoryBudget.Create(
            tenantId,
            request.CategoryId,
            request.Year,
            request.Month,
            request.AmountPlanned);

        await _budgetRepository.AddAsync(budget, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success(budget.Id);
    }
}

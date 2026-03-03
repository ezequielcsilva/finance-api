using Finance.Common.Application.Tenancy;
using Finance.Modules.Taxonomy.Application.Abstractions.Data;
using Finance.Modules.Taxonomy.Application.Categories;
using Finance.Modules.Taxonomy.Domain.Categories;

namespace Finance.Modules.Taxonomy.Infrastructure.Categories;

internal sealed class CategorySeeder : ICategorySeeder
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CategorySeeder(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, ICurrentTenant currentTenant)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task EnsureSeededAsync(CancellationToken cancellationToken = default)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();
        IReadOnlyList<Category> existing = await _categoryRepository.GetAllForTenantAsync(tenantId, includeArchived: true, cancellationToken);
        if (existing.Count > 0)
        {
            return;
        }

        foreach ((string group, string name) in DefaultCategories.AllIncome)
        {
            var category = Category.CreateSystem(tenantId, group, name, CategoryType.Income);
            await _categoryRepository.AddAsync(category, cancellationToken);
        }

        foreach ((string group, string name) in DefaultCategories.AllExpense)
        {
            var category = Category.CreateSystem(tenantId, group, name, CategoryType.Expense);
            await _categoryRepository.AddAsync(category, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

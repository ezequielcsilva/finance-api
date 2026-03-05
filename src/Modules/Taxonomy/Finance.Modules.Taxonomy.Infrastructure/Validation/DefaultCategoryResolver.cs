using Finance.Common.Application.Validation;
using Finance.Modules.Taxonomy.Application.Categories;
using Finance.Modules.Taxonomy.Domain.Categories;

namespace Finance.Modules.Taxonomy.Infrastructure.Validation;

internal sealed class DefaultCategoryResolver : IDefaultCategoryResolver
{
    private readonly ICategorySeeder _categorySeeder;
    private readonly ICategoryRepository _categoryRepository;

    public DefaultCategoryResolver(ICategorySeeder categorySeeder, ICategoryRepository categoryRepository)
    {
        _categorySeeder = categorySeeder;
        _categoryRepository = categoryRepository;
    }

    public async Task<Guid?> ResolveAsync(Guid tenantId, string group, string name, int type, CancellationToken cancellationToken = default)
    {
        await _categorySeeder.EnsureSeededAsync(cancellationToken);
        CategoryType categoryType = type == 1 ? CategoryType.Income : CategoryType.Expense;
        Category? category = await _categoryRepository.FindByGroupNameAndTypeAsync(tenantId, group, name, categoryType, cancellationToken);
        return category?.Id;
    }
}

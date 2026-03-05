using Finance.Common.Application.Localization;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Taxonomy.Application.Categories;
using Finance.Modules.Taxonomy.Application.Categories.GetCategories;
using Finance.Modules.Taxonomy.Domain.Categories;

namespace Finance.Modules.Taxonomy.Application.Categories.GetCategory;

internal sealed class GetCategoryHandler(
    ICategoryRepository categoryRepository,
    ICategorySeeder categorySeeder,
    ICategoryLocalization categoryLocalization,
    ICurrentTenant currentTenant) : IQueryHandler<GetCategoryQuery, CategoryResponse?>
{
    public async Task<Result<CategoryResponse?>> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        await categorySeeder.EnsureSeededAsync(cancellationToken);

        Category? category = await categoryRepository.FindByIdAsync(tenantId, request.CategoryId, cancellationToken);
        if (category is null)
        {
            return Result.Success<CategoryResponse?>(null);
        }

        string displayGroup = category.IsSystem ? categoryLocalization.GetDisplayGroup(category.Group) : category.Group;
        string displayName = category.IsSystem ? categoryLocalization.GetDisplayName(category.Group, category.Name) : category.Name;

        CategoryResponse dto = new(
            category.Id,
            category.Group,
            category.Name,
            category.Type,
            displayGroup,
            displayName,
            category.IsSystem,
            category.IsArchived);

        return Result.Success<CategoryResponse?>(dto);
    }
}

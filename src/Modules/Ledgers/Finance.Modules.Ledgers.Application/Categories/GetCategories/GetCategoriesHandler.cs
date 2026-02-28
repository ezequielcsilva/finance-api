using Finance.Common.Application.Localization;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Categories.GetCategories;

public sealed record GetCategoriesQuery(bool IncludeArchived = false) : IQuery<IReadOnlyList<CategoryResponse>>;

public sealed record CategoryResponse(
    Guid Id,
    string Group,
    string Name,
    CategoryType Type,
    string DisplayGroup,
    string DisplayName,
    bool IsSystem,
    bool IsArchived);

public sealed class GetCategoriesHandler : IQueryHandler<GetCategoriesQuery, IReadOnlyList<CategoryResponse>>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICategorySeeder _categorySeeder;
    private readonly ICategoryLocalization _categoryLocalization;
    private readonly ICurrentTenant _currentTenant;

    public GetCategoriesHandler(
        ICategoryRepository categoryRepository,
        ICategorySeeder categorySeeder,
        ICategoryLocalization categoryLocalization,
        ICurrentTenant currentTenant)
    {
        _categoryRepository = categoryRepository;
        _categorySeeder = categorySeeder;
        _categoryLocalization = categoryLocalization;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<CategoryResponse>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        await _categorySeeder.EnsureSeededAsync(cancellationToken).ConfigureAwait(false);

        IReadOnlyList<Category> categories = await _categoryRepository.GetAllForTenantAsync(
            tenantId,
            request.IncludeArchived,
            cancellationToken).ConfigureAwait(false);

        var response = categories
            .Select(c =>
            {
                string displayGroup = c.IsSystem ? _categoryLocalization.GetDisplayGroup(c.Group) : c.Group;
                string displayName = c.IsSystem ? _categoryLocalization.GetDisplayName(c.Group, c.Name) : c.Name;
                return new CategoryResponse(c.Id, c.Group, c.Name, c.Type, displayGroup, displayName, c.IsSystem, c.IsArchived);
            })
            .ToList();

        return Result.Success<IReadOnlyList<CategoryResponse>>(response);
    }
}

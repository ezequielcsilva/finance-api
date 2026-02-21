using Finance.Common.Application.Localization;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Categories;

namespace Finance.Modules.Ledger.Application.Categories.GetCategories;

public sealed record GetCategoriesQuery(bool IncludeArchived = false) : IQuery<IReadOnlyList<CategoryResponse>>;

public sealed record CategoryResponse(
    Guid Id,
    string Group,
    string Name,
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

    public async Task<Result<IReadOnlyList<CategoryResponse>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        await _categorySeeder.EnsureSeededAsync(cancellationToken);

        var categories = await _categoryRepository.GetAllForTenantAsync(
            tenantId,
            request.IncludeArchived,
            cancellationToken);

        var response = categories
            .Select(c =>
            {
                var displayGroup = c.IsSystem ? _categoryLocalization.GetDisplayGroup(c.Group) : c.Group;
                var displayName = c.IsSystem ? _categoryLocalization.GetDisplayName(c.Group, c.Name) : c.Name;
                return new CategoryResponse(c.Id, c.Group, c.Name, displayGroup, displayName, c.IsSystem, c.IsArchived);
            })
            .ToList();

        return Result.Success<IReadOnlyList<CategoryResponse>>(response);
    }
}

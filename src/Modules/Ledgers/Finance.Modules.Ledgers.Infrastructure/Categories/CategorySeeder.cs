using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Infrastructure.Categories;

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

    /// <summary>
    /// Garante que o tenant tenha as categorias default. Se não tiver nenhuma, cria todas.
    /// </summary>
    public async Task EnsureSeededAsync(CancellationToken cancellationToken = default)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Category> existing = await _categoryRepository.GetAllForTenantAsync(tenantId, includeArchived: true, cancellationToken).ConfigureAwait(false);
        if (existing.Count > 0)
        {
            return;
        }

        foreach ((string? group, string? name) in DefaultCategories.All)
        {
            CategoryType type = DefaultCategories.GetTypeForGroup(group);
            var category = Category.CreateSystem(tenantId, group, name, type);
            await _categoryRepository.AddAsync(category, cancellationToken).ConfigureAwait(false);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}

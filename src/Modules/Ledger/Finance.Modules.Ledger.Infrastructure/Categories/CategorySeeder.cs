using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Categories;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Infrastructure.Categories;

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
        var tenantId = _currentTenant.GetRequiredTenantId();

        var existing = await _categoryRepository.GetAllForTenantAsync(tenantId, includeArchived: true, cancellationToken);
        if (existing.Count > 0)
        {
            return;
        }

        foreach (var (group, name) in DefaultCategories.All)
        {
            var category = Category.CreateSystem(tenantId, group, name);
            await _categoryRepository.AddAsync(category, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

using Finance.Common.Application.Validation;
using Finance.Modules.Taxonomy.Application.Categories;

namespace Finance.Modules.Taxonomy.Infrastructure.Validation;

internal sealed class CategoryExistenceValidator : ICategoryExistenceValidator
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryExistenceValidator(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<bool> ExistsAsync(Guid tenantId, Guid categoryId, CancellationToken cancellationToken = default)
    {
        Domain.Categories.Category? category = await _categoryRepository.FindByIdAsync(tenantId, categoryId, cancellationToken);
        return category is not null;
    }

    public async Task<bool> ExistsForTypeAsync(Guid tenantId, Guid categoryId, int expectedType, CancellationToken cancellationToken = default)
    {
        Domain.Categories.Category? category = await _categoryRepository.FindByIdAsync(tenantId, categoryId, cancellationToken);
        return category is not null && (int)category.Type == expectedType;
    }
}

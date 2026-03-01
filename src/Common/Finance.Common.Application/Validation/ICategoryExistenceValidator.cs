namespace Finance.Common.Application.Validation;

/// <summary>
/// Validates that a taxonomy category exists. Implemented by Taxonomy module.
/// Used by Budgets and other modules that reference taxonomy.categories.id.
/// </summary>
public interface ICategoryExistenceValidator
{
    Task<bool> ExistsAsync(Guid tenantId, Guid categoryId, CancellationToken cancellationToken = default);
}

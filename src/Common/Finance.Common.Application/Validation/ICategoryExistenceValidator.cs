namespace Finance.Common.Application.Validation;

/// <summary>
/// Validates that a taxonomy category exists. Implemented by Taxonomy module.
/// Used by Budgets and other modules that reference taxonomy.categories.id.
/// </summary>
public interface ICategoryExistenceValidator
{
    Task<bool> ExistsAsync(Guid tenantId, Guid categoryId, CancellationToken cancellationToken = default);

    /// <summary>Valida que a categoria existe e é do tipo esperado (Income, Expense ou CreditCard).</summary>
    Task<bool> ExistsForTypeAsync(Guid tenantId, Guid categoryId, int expectedType, CancellationToken cancellationToken = default);
}

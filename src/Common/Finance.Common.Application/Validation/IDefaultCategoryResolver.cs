namespace Finance.Common.Application.Validation;

/// <summary>
/// Resolves default taxonomy category by group+name+type.
/// Implemented by Taxonomy module. Ensures tenant categories are seeded before lookup.
/// type: 0 = Expense, 1 = Income.
/// </summary>
public interface IDefaultCategoryResolver
{
    Task<Guid?> ResolveAsync(Guid tenantId, string group, string name, int type, CancellationToken cancellationToken = default);
}

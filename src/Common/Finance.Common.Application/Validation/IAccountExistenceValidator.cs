namespace Finance.Common.Application.Validation;

/// <summary>
/// Validates that a cash account exists. Implemented by Cash module.
/// Used by CreditCards and other modules that reference cash.accounts.id.
/// </summary>
public interface IAccountExistenceValidator
{
    Task<bool> ExistsAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);
}

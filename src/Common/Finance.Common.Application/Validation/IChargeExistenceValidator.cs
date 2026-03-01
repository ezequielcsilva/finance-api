namespace Finance.Common.Application.Validation;

/// <summary>
/// Validates that a credit card charge exists. Implemented by CreditCards module.
/// </summary>
public interface IChargeExistenceValidator
{
    Task<bool> ExistsAsync(Guid tenantId, Guid chargeId, CancellationToken cancellationToken = default);
}

namespace Finance.Common.Application.Validation;

/// <summary>
/// Validates that a bank exists (cash.banks). Implemented by Cash module.
/// Used by CreditCards when storing bank_id on cards.
/// </summary>
public interface IBankExistenceValidator
{
    Task<bool> ExistsAsync(Guid bankId, CancellationToken cancellationToken = default);
}

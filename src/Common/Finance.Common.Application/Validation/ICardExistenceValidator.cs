namespace Finance.Common.Application.Validation;

/// <summary>
/// Validates that a credit card exists. Implemented by CreditCards module.
/// Used by Imports and other modules that reference credit_cards.cards.id.
/// </summary>
public interface ICardExistenceValidator
{
    Task<bool> ExistsAsync(Guid tenantId, Guid cardId, CancellationToken cancellationToken = default);
}

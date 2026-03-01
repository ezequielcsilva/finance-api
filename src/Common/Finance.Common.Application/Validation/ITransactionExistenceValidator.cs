namespace Finance.Common.Application.Validation;

/// <summary>
/// Validates that a cash transaction exists. Implemented by Cash module.
/// </summary>
public interface ITransactionExistenceValidator
{
    Task<bool> ExistsAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default);
}

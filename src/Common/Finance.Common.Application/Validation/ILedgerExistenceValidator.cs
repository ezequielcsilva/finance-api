namespace Finance.Common.Application.Validation;

/// <summary>
/// Validates that a cash ledger exists. Implemented by Cash module.
/// Used by CreditCards and other modules that reference cash.ledgers.id.
/// </summary>
public interface ILedgerExistenceValidator
{
    Task<bool> ExistsAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default);
}

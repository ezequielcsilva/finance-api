namespace Finance.Modules.Ledgers.Application.Reconciliation;

/// <summary>
/// Returns groups of transaction IDs that appear to be duplicates (same account, date, amount, description).
/// Excludes transfer transactions.
/// </summary>
public interface IGetPotentialDuplicatesRepository
{
    Task<IReadOnlyList<PotentialDuplicateGroup>> GetPotentialDuplicatesAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);
}

public sealed record PotentialDuplicateGroup(
    Guid TenantId,
    Guid AccountId,
    DateOnly OccurredDate,
    decimal Amount,
    string Description,
    IReadOnlyList<Guid> TransactionIds);

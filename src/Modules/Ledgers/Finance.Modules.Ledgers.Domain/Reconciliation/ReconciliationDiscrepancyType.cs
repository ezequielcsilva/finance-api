namespace Finance.Modules.Ledgers.Domain.Reconciliation;

public enum ReconciliationDiscrepancyType
{
    /// <summary>
    /// Multiple transactions with same account, date, amount and description (possible duplicate import).
    /// </summary>
    PotentialDuplicate = 1
}

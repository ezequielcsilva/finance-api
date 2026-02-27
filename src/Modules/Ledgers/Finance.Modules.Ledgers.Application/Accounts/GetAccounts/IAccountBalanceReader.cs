namespace Finance.Modules.Ledgers.Application.Accounts.GetAccounts;

/// <summary>
/// Lê saldos de contas em batch (evita N+1). Retorna ledger_id para validar isolamento entre ledgers.
/// </summary>
public interface IAccountBalanceReader
{
    Task<IReadOnlyDictionary<Guid, (Guid LedgerId, decimal Balance)>> ReadAsync(
        Guid tenantId,
        IEnumerable<Guid> accountIds,
        CancellationToken cancellationToken = default);
}

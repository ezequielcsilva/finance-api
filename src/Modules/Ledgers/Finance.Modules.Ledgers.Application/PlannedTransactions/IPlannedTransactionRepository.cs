using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions;

public interface IPlannedTransactionRepository
{
    Task AddAsync(PlannedTransaction plannedTransaction, CancellationToken cancellationToken = default);
    Task<PlannedTransaction?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlannedTransaction>> GetByTenantLedgerYearMonthAsync(Guid tenantId, Guid? ledgerId, int year, int month, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retorna planned transactions no intervalo de datas (inclusivo), opcionalmente filtrado por ledger.
    /// </summary>
    Task<IReadOnlyList<PlannedTransaction>> GetByTenantLedgerDateRangeAsync(Guid tenantId, Guid? ledgerId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlannedTransaction>> GetPendingByDateAsync(Guid tenantId, DateOnly upTo, CancellationToken cancellationToken = default);
    Task<bool> ExistsBySourceLedgerAndDateAsync(Guid tenantId, string sourceType, Guid sourceId, Guid ledgerId, DateOnly plannedDate, CancellationToken cancellationToken = default);
    Task DeletePendingBySourceAsync(Guid tenantId, string sourceType, Guid sourceId, CancellationToken cancellationToken = default);
    Task DeletePendingBySourceLedgerAndDateAsync(Guid tenantId, string sourceType, Guid sourceId, Guid ledgerId, DateOnly plannedDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retorna planned transactions pendentes de InstallmentPlan do cartão que têm planned_date na data de vencimento da fatura.
    /// Usado para autopostar compras/parcelas ao pagar a fatura.
    /// </summary>
    Task<IReadOnlyList<PlannedTransaction>> GetPendingInstallmentsForCreditCardByDueDateAsync(
        Guid tenantId,
        Guid creditCardAccountId,
        DateOnly dueDate,
        CancellationToken cancellationToken = default);
}

namespace Finance.Modules.Cash.Application.RecurringRules;

/// <summary>
/// Projeta valores das recorrências em um intervalo de datas para cálculo de saldo previsto.
/// </summary>
public interface IRecurringRuleProjectionReader
{
    Task<(decimal Obligations, decimal PlannedIncomes)> GetProjectedAmountsAsync(
        Guid tenantId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);
}

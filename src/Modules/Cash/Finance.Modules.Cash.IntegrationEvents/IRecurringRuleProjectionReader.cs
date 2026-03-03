namespace Finance.Modules.Cash.IntegrationEvents;

/// <summary>
/// Projeta valores das recorrências em um intervalo de datas para cálculo de saldo previsto.
/// Contrato exposto para outros módulos (ex.: Reporting) sem criar dependência em Cash.Application.
/// </summary>
public interface IRecurringRuleProjectionReader
{
    Task<(decimal Obligations, decimal PlannedIncomes)> GetProjectedAmountsAsync(
        Guid tenantId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);
}

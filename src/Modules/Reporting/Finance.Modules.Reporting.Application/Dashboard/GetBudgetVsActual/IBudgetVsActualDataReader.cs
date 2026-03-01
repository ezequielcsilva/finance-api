namespace Finance.Modules.Reporting.Application.Dashboard.GetBudgetVsActual;

public interface IBudgetVsActualDataReader
{
    Task<BudgetVsActualResponse> ReadAsync(
        Guid tenantId,
        int year,
        int month,
        Guid? ledgerId,
        CancellationToken cancellationToken = default);
}

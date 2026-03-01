namespace Finance.Modules.Reporting.Application.Dashboard.GetDashboardByCategory;

public interface IDashboardByCategoryDataReader
{
    Task<DashboardByCategoryResponse> ReadAsync(
        Guid tenantId,
        int? year,
        int? month,
        Guid? ledgerId,
        string? type,
        CancellationToken cancellationToken = default);
}

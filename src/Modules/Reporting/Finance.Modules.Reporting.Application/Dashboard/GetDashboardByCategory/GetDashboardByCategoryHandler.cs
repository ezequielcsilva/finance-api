using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Reporting.Application.Dashboard.GetDashboardByCategory;

public sealed class GetDashboardByCategoryHandler(
    IDashboardByCategoryDataReader dataReader,
    ICurrentTenant currentTenant) : IQueryHandler<GetDashboardByCategoryQuery, DashboardByCategoryResponse>
{
    public async Task<Result<DashboardByCategoryResponse>> Handle(GetDashboardByCategoryQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        DashboardByCategoryResponse response = await dataReader.ReadAsync(
            tenantId,
            request.Year,
            request.Month,
            request.LedgerId,
            request.Type,
            cancellationToken);

        return Result.Success(response);
    }
}

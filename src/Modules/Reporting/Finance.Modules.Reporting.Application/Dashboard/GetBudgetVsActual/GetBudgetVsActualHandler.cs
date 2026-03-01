using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Reporting.Application.Dashboard.GetBudgetVsActual;

public sealed class GetBudgetVsActualHandler(
    IBudgetVsActualDataReader dataReader,
    ICurrentTenant currentTenant) : IQueryHandler<GetBudgetVsActualQuery, BudgetVsActualResponse>
{
    public async Task<Result<BudgetVsActualResponse>> Handle(
        GetBudgetVsActualQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        if (request.Month is < 1 or > 12)
        {
            return Result.Failure<BudgetVsActualResponse>(
                Error.Validation("Reporting.InvalidMonth", "Month must be between 1 and 12"));
        }

        if (request.Year is < 2000 or > 2100)
        {
            return Result.Failure<BudgetVsActualResponse>(
                Error.Validation("Reporting.InvalidYear", "Year must be between 2000 and 2100"));
        }

        BudgetVsActualResponse response = await dataReader.ReadAsync(
            tenantId,
            request.Year,
            request.Month,
            request.LedgerId,
            cancellationToken);

        return Result.Success(response);
    }
}

using Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;
using NSubstitute;
using Xunit;

namespace Finance.Tests.Unit.Dashboard;

public sealed class GetDashboardSummaryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsResponseWithNewFields()
    {
        var tenantId = Guid.NewGuid();

        var dataReader = Substitute.For<IDashboardDataReader>();
        dataReader.ReadAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(new DashboardDataDto(
                TotalBalance: 10000m,
                BurnRate: 500m,
                TotalObligationsNext30Days: 2000m,
                TotalCardEstimateNext30Days: 0m,
                ProjectedFreeCash: 8000m,
                LedgerBalances: []));

        var currentTenant = Substitute.For<Finance.Common.Infrastructure.Tenancy.ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new GetDashboardSummaryHandler(dataReader, currentTenant);

        var result = await handler.Handle(new GetDashboardSummaryQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(10000m, result.Value.Balance);
        Assert.Equal(500m, result.Value.BurnRate);
        Assert.Equal(2000m, result.Value.TotalObligationsNext30Days);
        Assert.Equal(0m, result.Value.TotalCardEstimateNext30Days);
        Assert.Equal(8000m, result.Value.ProjectedFreeCash);
    }
}

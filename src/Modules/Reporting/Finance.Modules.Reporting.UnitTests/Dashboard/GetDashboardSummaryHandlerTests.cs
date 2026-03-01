using Finance.Common.Application.Tenancy;
using Finance.Modules.Reporting.Application.Dashboard.GetDashboardSummary;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Reporting.UnitTests.Dashboard;

public sealed class GetDashboardSummaryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsResponseWithNewFields()
    {
        var tenantId = Guid.NewGuid();

        var dataReader = Substitute.For<IDashboardDataReader>();
        dataReader.ReadAsync(tenantId, null, null, null, Arg.Any<CancellationToken>())
            .Returns(new DashboardDataDto(
                TotalBalance: 10000m,
                BurnRate: 500m,
                CutoffAtUtc: DateTime.UtcNow,
                Reserved: 0m,
                Available: 10000m,
                CurrencyCode: "BRL",
                TotalObligationsNext30Days: 2000m,
                TotalPlannedIncomesNext30Days: 500m,
                TotalCardEstimateNext30Days: 0m,
                ProjectedFreeCash: 8500m,
                LedgerBalances: []));

        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new GetDashboardSummaryHandler(dataReader, currentTenant);

        var result = await handler.Handle(new GetDashboardSummaryQuery(null, null, null), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Balance.Should().Be(10000m);
        result.Value.BurnRate.Should().Be(500m);
        result.Value.TotalObligationsNext30Days.Should().Be(2000m);
        result.Value.TotalCardEstimateNext30Days.Should().Be(0m);
        result.Value.ProjectedFreeCash.Should().Be(8500m);
    }
}

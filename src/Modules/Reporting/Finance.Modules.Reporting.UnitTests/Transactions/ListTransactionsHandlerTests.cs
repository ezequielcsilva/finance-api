using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Reporting.Application.Transactions.ListTransactions;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Reporting.UnitTests.Transactions;

public sealed class ListTransactionsHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsPagedTimeline()
    {
        Guid tenantId = Guid.NewGuid();
        var items = new List<TransactionListItemDto>
        {
            new("Actual", Guid.NewGuid(), DateTime.UtcNow, -100m, "Desc", Guid.NewGuid(), null, null, null, null, [], null, null)
        };

        var reader = Substitute.For<ITransactionTimelineReader>();
        reader.GetTimelineAsync(tenantId, Arg.Any<Guid?>(), Arg.Any<Guid?>(), Arg.Any<DateOnly>(), Arg.Any<DateOnly>(), Arg.Any<string?>(), Arg.Any<Guid?>(), 1, 20, true, Arg.Any<CancellationToken>())
            .Returns((items, 1));

        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new ListTransactionsHandler(reader, currentTenant);

        Result<ListTransactionsResponse> result = await handler.Handle(
            new ListTransactionsQuery(Page: 1, PageSize: 20),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().HaveCount(1);
        result.Value.TotalCount.Should().Be(1);
        result.Value.Page.Should().Be(1);
        result.Value.PageSize.Should().Be(20);
    }

    [Fact]
    public async Task Handle_ExcludesPlannedWhenIncludePlannedFalse()
    {
        Guid tenantId = Guid.NewGuid();

        var reader = Substitute.For<ITransactionTimelineReader>();
        reader.GetTimelineAsync(tenantId, Arg.Any<Guid?>(), Arg.Any<Guid?>(), Arg.Any<DateOnly>(), Arg.Any<DateOnly>(), Arg.Any<string?>(), Arg.Any<Guid?>(), Arg.Any<int>(), Arg.Any<int>(), false, Arg.Any<CancellationToken>())
            .Returns((new List<TransactionListItemDto>(), 0));

        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new ListTransactionsHandler(reader, currentTenant);

        Result<ListTransactionsResponse> result = await handler.Handle(
            new ListTransactionsQuery(IncludePlanned: false),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await reader.Received(1).GetTimelineAsync(Arg.Any<Guid>(), Arg.Any<Guid?>(), Arg.Any<Guid?>(), Arg.Any<DateOnly>(), Arg.Any<DateOnly>(), Arg.Any<string?>(), Arg.Any<Guid?>(), Arg.Any<int>(), Arg.Any<int>(), false, Arg.Any<CancellationToken>());
    }
}

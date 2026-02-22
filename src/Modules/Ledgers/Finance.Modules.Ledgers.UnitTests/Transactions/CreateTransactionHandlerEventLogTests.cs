using Finance.Common.Application.EventLog;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using FluentAssertions;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.Transactions;

public sealed class CreateTransactionHandlerEventLogTests
{
    [Fact]
    public async Task Handle_AfterSuccess_AppendsEventWithCorrectTenantAndType()
    {
        var tenantId = Guid.NewGuid();
        var accountId = Guid.NewGuid();

        var transactionRepository = Substitute.For<ITransactionRepository>();
        var category = Category.CreateCustom(tenantId, "test", "Test");
        var categoryRepository = Substitute.For<ICategoryRepository>();
        categoryRepository.FindByIdAsync(tenantId, category.Id, Arg.Any<CancellationToken>())
            .Returns(category);

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.UserId.Returns(Guid.NewGuid());

        var eventLogWriter = Substitute.For<IEventLogWriter>();

        var scopeFactory = Substitute.For<IServiceScopeFactory>();
        var scope = Substitute.For<IServiceScope>();
        var serviceProvider = Substitute.For<IServiceProvider>();
        scope.ServiceProvider.Returns(serviceProvider);
        scopeFactory.CreateScope().Returns(scope);

        var handler = new CreateTransactionHandler(
            transactionRepository,
            categoryRepository,
            unitOfWork,
            currentTenant,
            currentUser,
            eventLogWriter,
            scopeFactory);

        var command = new CreateTransactionCommand(
            accountId,
            100m,
            "Test",
            DateTime.UtcNow,
            category.Id);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await eventLogWriter.Received(1).AppendAsync(
            Arg.Is<EventLogEntry>(e =>
                e.TenantId == tenantId &&
                e.EventType == "ledger.transaction.created" &&
                e.AggregateType == "Transaction" &&
                e.Severity == "Info"),
            Arg.Any<CancellationToken>());
    }
}

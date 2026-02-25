using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Application.CostCenters;
using Finance.Modules.Ledgers.Application.LedgerPeriods;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.Transactions;

public sealed class CreateTransactionHandlerEventLogTests
{
    [Fact]
    public async Task Handle_AfterSuccess_AddsTransaction()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var account = Account.Create(tenantId, ledgerId, "Conta", "001");
        var accountId = account.Id;

        var transactionRepository = Substitute.For<ITransactionRepository>();
        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, accountId, Arg.Any<CancellationToken>())
            .Returns(account);

        var category = Category.CreateCustom(tenantId, "test", "Test", CategoryType.Expense);
        var categoryRepository = Substitute.For<ICategoryRepository>();
        categoryRepository.FindByIdAsync(tenantId, category.Id, Arg.Any<CancellationToken>())
            .Returns(category);

        var costCenterRepository = Substitute.For<ICostCenterRepository>();
        var ledgerPeriodRepository = Substitute.For<ILedgerPeriodRepository>();
        ledgerPeriodRepository.IsPeriodClosedAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.UserId.Returns(Guid.NewGuid());

        var scopeFactory = Substitute.For<IServiceScopeFactory>();
        var scope = Substitute.For<IServiceScope>();
        var serviceProvider = Substitute.For<IServiceProvider>();
        scope.ServiceProvider.Returns(serviceProvider);
        scopeFactory.CreateScope().Returns(scope);

        var handler = new CreateTransactionHandler(
            transactionRepository,
            accountRepository,
            categoryRepository,
            costCenterRepository,
            ledgerPeriodRepository,
            unitOfWork,
            currentTenant,
            currentUser,
            scopeFactory);

        var command = new CreateTransactionCommand(
            accountId,
            100m,
            "Test",
            DateTime.UtcNow,
            category.Id);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await transactionRepository.Received(1).AddAsync(Arg.Is<Transaction>(t =>
            t.Amount == 100m &&
            t.Description == "Test"),
            Arg.Any<CancellationToken>());
    }
}

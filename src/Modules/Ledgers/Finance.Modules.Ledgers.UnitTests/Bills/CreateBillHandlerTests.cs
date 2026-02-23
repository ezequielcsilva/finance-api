using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.Bills.CreateBill;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.DependencyInjection;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.Bills;

public sealed class CreateBillHandlerTests
{
    [Fact]
    public async Task Handle_WithValidCommand_CreatesBill()
    {
        var tenantId = Guid.NewGuid();
        var ledger = Ledger.Create(tenantId, LedgerType.PF, "Pessoal");
        var ledgerId = ledger.Id;
        var account = Account.Create(tenantId, ledgerId, "Conta Corrente", "12345");
        var accountId = account.Id;

        var billRepository = Substitute.For<IBillRepository>();
        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, accountId, Arg.Any<CancellationToken>())
            .Returns(account);

        var ledgerRepository = Substitute.For<ILedgerRepository>();
        ledgerRepository.FindByIdAsync(tenantId, ledgerId, Arg.Any<CancellationToken>())
            .Returns(ledger);

        var unitOfWork = Substitute.For<IUnitOfWork>();

        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var currentUser = Substitute.For<ICurrentUser>();
        var scopeFactory = Substitute.For<IServiceScopeFactory>();
        var scope = Substitute.For<IServiceScope>();
        var serviceProvider = Substitute.For<IServiceProvider>();
        scope.ServiceProvider.Returns(serviceProvider);
        scopeFactory.CreateScope().Returns(scope);

        var handler = new CreateBillHandler(
            billRepository,
            accountRepository,
            ledgerRepository,
            unitOfWork,
            currentTenant,
            currentUser,
            scopeFactory);

        var command = new CreateBillCommand(
            ledgerId,
            "Aluguel",
            2000m,
            10,
            BillFrequency.Monthly,
            "Housing",
            true,
            accountId);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await billRepository.Received(1).AddAsync(Arg.Is<Bill>(b =>
            b.Name == "Aluguel" &&
            b.Amount == 2000m &&
            b.DueDay == 10 &&
            b.LedgerId == ledgerId), Arg.Any<CancellationToken>());
    }
}

using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Bills;
using Finance.Modules.Ledger.Application.PlannedTransactions;
using Finance.Modules.Ledger.Application.PlannedTransactions.GenerateMonth;
using Finance.Modules.Ledger.Application.TransferPlans;
using Finance.Modules.Ledger.Domain;
using NSubstitute;
using Xunit;

namespace Finance.Tests.Unit.PlannedTransactions;

public sealed class GenerateMonthHandlerTests
{
    [Fact]
    public async Task Handle_WithBills_GeneratesPlannedTransactions()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var billId = Guid.NewGuid();
        var accountId = Guid.NewGuid();

        var bill = Bill.Create(
            tenantId,
            ledgerId,
            "Aluguel",
            2000m,
            10,
            BillFrequency.Monthly,
            "Housing",
            true,
            accountId);

        var billRepository = Substitute.For<IBillRepository>();
        billRepository.GetByTenantAndLedgerAsync(tenantId, null, Arg.Any<CancellationToken>())
            .Returns(new List<Bill> { bill });

        var transferPlanRepository = Substitute.For<ITransferPlanRepository>();
        transferPlanRepository.GetEnabledByTenantAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(new List<TransferPlan>());

        var plannedTransactionRepository = Substitute.For<IPlannedTransactionRepository>();
        plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(
                tenantId,
                PlannedTransactionSourceType.Bill,
                bill.Id,
                ledgerId,
                new DateOnly(2025, 3, 10),
                Arg.Any<CancellationToken>())
            .Returns(false);

        var unitOfWork = Substitute.For<Finance.Modules.Ledger.Application.Abstractions.Data.IUnitOfWork>();

        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new GenerateMonthHandler(
            billRepository,
            transferPlanRepository,
            plannedTransactionRepository,
            unitOfWork,
            currentTenant);

        var result = await handler.Handle(new GenerateMonthCommand(2025, 3), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value.GeneratedCount);
        await plannedTransactionRepository.Received(1).AddAsync(Arg.Any<PlannedTransaction>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTransferPlan_GeneratesTwoPlannedTransactions()
    {
        var tenantId = Guid.NewGuid();
        var fromLedgerId = Guid.NewGuid();
        var toLedgerId = Guid.NewGuid();
        var planId = Guid.NewGuid();

        var plan = TransferPlan.Create(
            tenantId,
            fromLedgerId,
            toLedgerId,
            TransferPlanRuleType.DayOfMonth,
            15,
            TransferPlanAmountType.Fixed,
            5000m,
            TransferKind.ProLabore,
            true);

        var billRepository = Substitute.For<IBillRepository>();
        billRepository.GetByTenantAndLedgerAsync(tenantId, null, Arg.Any<CancellationToken>())
            .Returns(new List<Bill>());

        var transferPlanRepository = Substitute.For<ITransferPlanRepository>();
        transferPlanRepository.GetEnabledByTenantAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(new List<TransferPlan> { plan });

        var plannedTransactionRepository = Substitute.For<IPlannedTransactionRepository>();
        plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(
                Arg.Any<Guid>(),
                Arg.Any<string>(),
                Arg.Any<Guid>(),
                Arg.Any<Guid>(),
                Arg.Any<DateOnly>(),
                Arg.Any<CancellationToken>())
            .Returns(false);

        var unitOfWork = Substitute.For<Finance.Modules.Ledger.Application.Abstractions.Data.IUnitOfWork>();

        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new GenerateMonthHandler(
            billRepository,
            transferPlanRepository,
            plannedTransactionRepository,
            unitOfWork,
            currentTenant);

        var result = await handler.Handle(new GenerateMonthCommand(2025, 3), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.GeneratedCount);
        await plannedTransactionRepository.Received(2).AddAsync(Arg.Any<PlannedTransaction>(), Arg.Any<CancellationToken>());
    }
}

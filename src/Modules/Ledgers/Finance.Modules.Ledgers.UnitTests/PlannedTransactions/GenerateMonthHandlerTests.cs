using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateMonth;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Bills;
using Finance.Modules.Ledgers.Domain.Goals;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.PlannedTransactions;

public sealed class GenerateMonthHandlerTests
{
    [Fact]
    public async Task Handle_WithBills_GeneratesPlannedTransactions()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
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

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.GetByTenantAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(new List<InstallmentPlan>());

        var settlementRepository = Substitute.For<IInstallmentSettlementRepository>();

        var goalRepository = Substitute.For<IGoalRepository>();
        goalRepository.GetByTenantAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(new List<Goal>());

        var billPaymentRepository = Substitute.For<IBillPaymentRepository>();
        billPaymentRepository.ExistsForBillAndDateAsync(tenantId, bill.Id, new DateOnly(2025, 3, 10), Arg.Any<CancellationToken>())
            .Returns(false);

        var plannedTransactionRepository = Substitute.For<IPlannedTransactionRepository>();
        plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(
                tenantId,
                PlannedTransactionSourceType.Bill,
                bill.Id,
                ledgerId,
                new DateOnly(2025, 3, 10),
                Arg.Any<CancellationToken>())
            .Returns(false);

        var unitOfWork = Substitute.For<IUnitOfWork>();

        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new GenerateMonthHandler(
            billRepository,
            billPaymentRepository,
            installmentPlanRepository,
            settlementRepository,
            transferPlanRepository,
            goalRepository,
            plannedTransactionRepository,
            unitOfWork,
            currentTenant);

        var result = await handler.Handle(new GenerateMonthCommand(2025, 3), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.GeneratedCount.Should().Be(1);
        await plannedTransactionRepository.Received(1).AddAsync(Arg.Any<PlannedTransaction>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTransferPlan_GeneratesTwoPlannedTransactions()
    {
        var tenantId = Guid.NewGuid();
        var fromLedgerId = Guid.NewGuid();
        var toLedgerId = Guid.NewGuid();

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

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.GetByTenantAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(new List<InstallmentPlan>());

        var settlementRepository = Substitute.For<IInstallmentSettlementRepository>();

        var goalRepository = Substitute.For<IGoalRepository>();
        goalRepository.GetByTenantAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(new List<Goal>());

        var billPaymentRepository = Substitute.For<IBillPaymentRepository>();
        billPaymentRepository.ExistsForBillAndDateAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var plannedTransactionRepository = Substitute.For<IPlannedTransactionRepository>();
        plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(
                Arg.Any<Guid>(),
                Arg.Any<string>(),
                Arg.Any<Guid>(),
                Arg.Any<Guid>(),
                Arg.Any<DateOnly>(),
                Arg.Any<CancellationToken>())
            .Returns(false);

        var unitOfWork = Substitute.For<IUnitOfWork>();

        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new GenerateMonthHandler(
            billRepository,
            billPaymentRepository,
            installmentPlanRepository,
            settlementRepository,
            transferPlanRepository,
            goalRepository,
            plannedTransactionRepository,
            unitOfWork,
            currentTenant);

        var result = await handler.Handle(new GenerateMonthCommand(2025, 3), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.GeneratedCount.Should().Be(2);
        await plannedTransactionRepository.Received(2).AddAsync(Arg.Any<PlannedTransaction>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithInstallmentPlan_GeneratesPlannedTransactionForMonth()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var accountId = Guid.NewGuid();

        var installmentPlan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            accountId,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1000m,
            3,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var billRepository = Substitute.For<IBillRepository>();
        billRepository.GetByTenantAndLedgerAsync(tenantId, null, Arg.Any<CancellationToken>())
            .Returns(new List<Bill>());

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.GetByTenantAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(new List<InstallmentPlan> { installmentPlan });

        var settlementRepository = Substitute.For<IInstallmentSettlementRepository>();
        settlementRepository.GetTotalSettledNetAmountByPlanAsync(installmentPlan.Id, Arg.Any<CancellationToken>())
            .Returns(0m);

        var transferPlanRepository = Substitute.For<ITransferPlanRepository>();
        transferPlanRepository.GetEnabledByTenantAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(new List<TransferPlan>());

        var goalRepository = Substitute.For<IGoalRepository>();
        goalRepository.GetByTenantAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(new List<Goal>());

        var billPaymentRepository = Substitute.For<IBillPaymentRepository>();
        billPaymentRepository.ExistsForBillAndDateAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var plannedTransactionRepository = Substitute.For<IPlannedTransactionRepository>();
        plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(
                tenantId,
                PlannedTransactionSourceType.InstallmentPlan,
                installmentPlan.Id,
                ledgerId,
                new DateOnly(2026, 3, 10),
                Arg.Any<CancellationToken>())
            .Returns(false);

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new GenerateMonthHandler(
            billRepository,
            billPaymentRepository,
            installmentPlanRepository,
            settlementRepository,
            transferPlanRepository,
            goalRepository,
            plannedTransactionRepository,
            unitOfWork,
            currentTenant);

        var result = await handler.Handle(new GenerateMonthCommand(2026, 3), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.GeneratedCount.Should().Be(1);
        await plannedTransactionRepository.Received(1).AddAsync(
            Arg.Is<PlannedTransaction>(p =>
                p.SourceType == PlannedTransactionSourceType.InstallmentPlan &&
                p.SourceId == installmentPlan.Id &&
                p.Amount == -333.33m),
            Arg.Any<CancellationToken>());
    }
}

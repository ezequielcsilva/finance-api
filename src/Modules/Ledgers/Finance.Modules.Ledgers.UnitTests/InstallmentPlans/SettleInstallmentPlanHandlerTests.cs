using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.InstallmentPlans.SettleInstallmentPlan;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;
using FluentAssertions;
using MediatR;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.InstallmentPlans;

public sealed class SettleInstallmentPlanHandlerTests
{
    [Fact]
    public async Task Handle_ByInstallment_CreatesSettlementAndTransaction()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var paymentAccount = Account.Create(tenantId, ledgerId, "Corrente", "2");
        var planAccount = Account.CreateCreditCard(tenantId, ledgerId, "Cartão", "1", 10, 20, paymentAccount.Id);
        var planId = Guid.NewGuid();
        var transactionId = Guid.NewGuid();

        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            planAccount.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, planId, Arg.Any<CancellationToken>())
            .Returns(plan);

        var settlementRepository = Substitute.For<IInstallmentSettlementRepository>();
        settlementRepository.GetTotalSettledNetAmountByPlanAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(0m);

        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, planAccount.Id, Arg.Any<CancellationToken>())
            .Returns(planAccount);
        accountRepository.FindByIdAsync(tenantId, paymentAccount.Id, Arg.Any<CancellationToken>())
            .Returns(paymentAccount);

        var sender = Substitute.For<ISender>();
        sender.Send(Arg.Any<IRequest<Result<Guid>>>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(transactionId));

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new SettleInstallmentPlanHandler(
            installmentPlanRepository,
            settlementRepository,
            accountRepository,
            unitOfWork,
            currentTenant,
            sender);

        var command = new SettleInstallmentPlanCommand(
            planId,
            paymentAccount.Id,
            100m,
            0m,
            null,
            InstallmentNumber: 1);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await settlementRepository.Received(1).AddAsync(
            Arg.Is<InstallmentSettlement>(s =>
                s.InstallmentPlanId == planId &&
                s.SettledAmount == 100m &&
                s.SettlementKind == SettlementKind.ByInstallment &&
                s.InstallmentNumber == 1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Extraordinary_CreatesSettlementWithoutInstallmentNumber()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var planAccount = Account.Create(tenantId, ledgerId, "Financiamento", "1");
        var paymentAccount = Account.Create(tenantId, ledgerId, "Corrente", "2");
        var planId = Guid.NewGuid();
        var transactionId = Guid.NewGuid();

        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            planAccount.Id,
            InstallmentPlanKind.DebtFinancing,
            "Financiamento",
            null,
            10000m,
            24,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, planId, Arg.Any<CancellationToken>())
            .Returns(plan);

        var settlementRepository = Substitute.For<IInstallmentSettlementRepository>();
        settlementRepository.GetTotalSettledNetAmountByPlanAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(500m);

        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, planAccount.Id, Arg.Any<CancellationToken>())
            .Returns(planAccount);
        accountRepository.FindByIdAsync(tenantId, paymentAccount.Id, Arg.Any<CancellationToken>())
            .Returns(paymentAccount);

        var sender = Substitute.For<ISender>();
        sender.Send(Arg.Any<IRequest<Result<Guid>>>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(transactionId));

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new SettleInstallmentPlanHandler(
            installmentPlanRepository,
            settlementRepository,
            accountRepository,
            unitOfWork,
            currentTenant,
            sender);

        var command = new SettleInstallmentPlanCommand(
            planId,
            paymentAccount.Id,
            200m,
            10m,
            null,
            InstallmentNumber: null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await settlementRepository.Received(1).AddAsync(
            Arg.Is<InstallmentSettlement>(s =>
                s.InstallmentPlanId == planId &&
                s.SettledAmount == 200m &&
                s.DiscountAmount == 10m &&
                s.SettlementKind == SettlementKind.Extraordinary &&
                s.InstallmentNumber == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_PlanFullySettled_ReturnsValidationError()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var paymentAccount = Account.Create(tenantId, ledgerId, "Corrente", "2");
        var planAccount = Account.CreateCreditCard(tenantId, ledgerId, "Cartão", "1", 10, 20, paymentAccount.Id);
        var planId = Guid.NewGuid();

        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            planAccount.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, planId, Arg.Any<CancellationToken>())
            .Returns(plan);

        var settlementRepository = Substitute.For<IInstallmentSettlementRepository>();
        settlementRepository.GetTotalSettledNetAmountByPlanAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(1200m);

        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, planAccount.Id, Arg.Any<CancellationToken>())
            .Returns(planAccount);
        accountRepository.FindByIdAsync(tenantId, paymentAccount.Id, Arg.Any<CancellationToken>())
            .Returns(paymentAccount);

        var sender = Substitute.For<ISender>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new SettleInstallmentPlanHandler(
            installmentPlanRepository,
            settlementRepository,
            accountRepository,
            unitOfWork,
            currentTenant,
            sender);

        var command = new SettleInstallmentPlanCommand(
            planId,
            paymentAccount.Id,
            100m,
            0m,
            null,
            InstallmentNumber: 1);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("InstallmentPlan.Invalid");
        await settlementRepository.DidNotReceive().AddAsync(Arg.Any<InstallmentSettlement>(), Arg.Any<CancellationToken>());
        await sender.DidNotReceive().Send(Arg.Any<IRequest<Result<Guid>>>(), Arg.Any<CancellationToken>());
    }
}

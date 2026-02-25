using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.InstallmentPlans.CreateInstallmentPlan;
using Finance.Modules.Ledgers.Domain;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.InstallmentPlans;

public sealed class CreateInstallmentPlanHandlerTests
{
    [Fact]
    public async Task Handle_WithCreditCardAccount_CreatesInstallmentPlan()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var checkingAccount = Account.Create(tenantId, ledgerId, "Conta Corrente", "12345");
        var creditCardAccount = Account.CreateCreditCard(
            tenantId,
            ledgerId,
            "Cartao",
            "54321",
            10,
            20,
            checkingAccount.Id);

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, creditCardAccount.Id, Arg.Any<CancellationToken>())
            .Returns(creditCardAccount);

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new CreateInstallmentPlanHandler(
            installmentPlanRepository,
            accountRepository,
            unitOfWork,
            currentTenant);

        var command = new CreateInstallmentPlanCommand(creditCardAccount.Id, 1200m, 12);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await installmentPlanRepository.Received(1).AddAsync(Arg.Is<InstallmentPlan>(p =>
            p.AccountId == creditCardAccount.Id &&
            p.TotalAmount == 1200m &&
            p.InstallmentCount == 12), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithCheckingAccount_ReturnsValidationError()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var checkingAccount = Account.Create(tenantId, ledgerId, "Conta Corrente", "12345");

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, checkingAccount.Id, Arg.Any<CancellationToken>())
            .Returns(checkingAccount);

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new CreateInstallmentPlanHandler(
            installmentPlanRepository,
            accountRepository,
            unitOfWork,
            currentTenant);

        var command = new CreateInstallmentPlanCommand(checkingAccount.Id, 1200m, 12);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("InstallmentPlan.AccountTypeInvalid");
        await installmentPlanRepository.DidNotReceive().AddAsync(Arg.Any<InstallmentPlan>(), Arg.Any<CancellationToken>());
    }
}

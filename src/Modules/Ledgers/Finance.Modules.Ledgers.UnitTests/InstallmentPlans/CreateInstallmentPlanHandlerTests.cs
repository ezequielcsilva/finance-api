using Finance.Common.Application.Clock;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Categories;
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
        var categoryRepository = Substitute.For<ICategoryRepository>();

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);
        var dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc));

        var handler = new CreateInstallmentPlanHandler(
            installmentPlanRepository,
            accountRepository,
            categoryRepository,
            unitOfWork,
            currentTenant,
            dateTimeProvider);

        var command = new CreateInstallmentPlanCommand(
            creditCardAccount.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await installmentPlanRepository.Received(1).AddAsync(Arg.Is<InstallmentPlan>(p =>
            p.AccountId == creditCardAccount.Id &&
            p.LedgerId == ledgerId &&
            p.Kind == InstallmentPlanKind.CreditCardPurchase &&
            p.Description == "Notebook" &&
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
        var categoryRepository = Substitute.For<ICategoryRepository>();

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);
        var dateTimeProvider = Substitute.For<IDateTimeProvider>();

        var handler = new CreateInstallmentPlanHandler(
            installmentPlanRepository,
            accountRepository,
            categoryRepository,
            unitOfWork,
            currentTenant,
            dateTimeProvider);

        var command = new CreateInstallmentPlanCommand(
            checkingAccount.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("InstallmentPlan.AccountTypeInvalid");
        await installmentPlanRepository.DidNotReceive().AddAsync(Arg.Any<InstallmentPlan>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithCheckingAccountAndDebtFinancing_CreatesInstallmentPlan()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var checkingAccount = Account.Create(tenantId, ledgerId, "Conta Corrente", "12345");

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, checkingAccount.Id, Arg.Any<CancellationToken>())
            .Returns(checkingAccount);
        var categoryRepository = Substitute.For<ICategoryRepository>();

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);
        var dateTimeProvider = Substitute.For<IDateTimeProvider>();

        var handler = new CreateInstallmentPlanHandler(
            installmentPlanRepository,
            accountRepository,
            categoryRepository,
            unitOfWork,
            currentTenant,
            dateTimeProvider);

        var command = new CreateInstallmentPlanCommand(
            checkingAccount.Id,
            InstallmentPlanKind.DebtFinancing,
            "Financiamento carro",
            null,
            36000m,
            48,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 5));

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await installmentPlanRepository.Received(1).AddAsync(
            Arg.Is<InstallmentPlan>(p =>
                p.Kind == InstallmentPlanKind.DebtFinancing &&
                p.AccountId == checkingAccount.Id),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithoutDates_WithCreditCard_AutoFillsFromClosingAndDueDay()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var checkingAccount = Account.Create(tenantId, ledgerId, "Conta Corrente", "12345");
        var creditCardAccount = Account.CreateCreditCard(
            tenantId,
            ledgerId,
            "Cartao",
            "54321",
            closingDay: 10,
            dueDay: 15,
            checkingAccount.Id);

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, creditCardAccount.Id, Arg.Any<CancellationToken>())
            .Returns(creditCardAccount);
        var categoryRepository = Substitute.For<ICategoryRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);
        var dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(new DateTime(2026, 2, 5, 12, 0, 0, DateTimeKind.Utc)); // day 5 <= closing 10 -> due Feb 15

        var handler = new CreateInstallmentPlanHandler(
            installmentPlanRepository,
            accountRepository,
            categoryRepository,
            unitOfWork,
            currentTenant,
            dateTimeProvider);

        var command = new CreateInstallmentPlanCommand(
            creditCardAccount.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Compra sem datas",
            null,
            600m,
            3,
            PurchaseDate: null,
            FirstInstallmentDate: null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await installmentPlanRepository.Received(1).AddAsync(
            Arg.Is<InstallmentPlan>(p =>
                p.PurchaseDate == new DateOnly(2026, 2, 5) &&
                p.FirstInstallmentDate == new DateOnly(2026, 2, 15)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CreditCardPurchase_WithInstallmentCount1_AcceptsSingleInstallment()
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
        var categoryRepository = Substitute.For<ICategoryRepository>();

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);
        var dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(new DateTime(2026, 2, 5, 12, 0, 0, DateTimeKind.Utc));

        var handler = new CreateInstallmentPlanHandler(
            installmentPlanRepository,
            accountRepository,
            categoryRepository,
            unitOfWork,
            currentTenant,
            dateTimeProvider);

        var command = new CreateInstallmentPlanCommand(
            creditCardAccount.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Compra à vista",
            null,
            800m,
            1,
            new DateOnly(2026, 2, 5),
            new DateOnly(2026, 3, 20));

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await installmentPlanRepository.Received(1).AddAsync(
            Arg.Is<InstallmentPlan>(p =>
                p.Kind == InstallmentPlanKind.CreditCardPurchase &&
                p.InstallmentCount == 1 &&
                p.TotalAmount == 800m),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DebtFinancing_WithInstallmentCount1_ReturnsValidationError()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var checkingAccount = Account.Create(tenantId, ledgerId, "Conta Corrente", "12345");

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, checkingAccount.Id, Arg.Any<CancellationToken>())
            .Returns(checkingAccount);
        var categoryRepository = Substitute.For<ICategoryRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);
        var dateTimeProvider = Substitute.For<IDateTimeProvider>();

        var handler = new CreateInstallmentPlanHandler(
            installmentPlanRepository,
            accountRepository,
            categoryRepository,
            unitOfWork,
            currentTenant,
            dateTimeProvider);

        var command = new CreateInstallmentPlanCommand(
            checkingAccount.Id,
            InstallmentPlanKind.DebtFinancing,
            "Financiamento 1x",
            null,
            5000m,
            1,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 1));

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("InstallmentPlan.Invalid");
        result.Error.Description.Should().Contain("at least 2");
        await installmentPlanRepository.DidNotReceive().AddAsync(Arg.Any<InstallmentPlan>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithoutDates_WithDebtFinancing_UsesTodayAsBothDates()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var checkingAccount = Account.Create(tenantId, ledgerId, "Conta Corrente", "12345");

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository.FindByIdAsync(tenantId, checkingAccount.Id, Arg.Any<CancellationToken>())
            .Returns(checkingAccount);
        var categoryRepository = Substitute.For<ICategoryRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);
        var dateTimeProvider = Substitute.For<IDateTimeProvider>();
        var today = new DateOnly(2026, 3, 20);
        dateTimeProvider.UtcNow.Returns(today.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));

        var handler = new CreateInstallmentPlanHandler(
            installmentPlanRepository,
            accountRepository,
            categoryRepository,
            unitOfWork,
            currentTenant,
            dateTimeProvider);

        var command = new CreateInstallmentPlanCommand(
            checkingAccount.Id,
            InstallmentPlanKind.DebtFinancing,
            "Financiamento sem datas",
            null,
            12000m,
            12,
            PurchaseDate: null,
            FirstInstallmentDate: null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await installmentPlanRepository.Received(1).AddAsync(
            Arg.Is<InstallmentPlan>(p =>
                p.PurchaseDate == today &&
                p.FirstInstallmentDate == today),
            Arg.Any<CancellationToken>());
    }
}

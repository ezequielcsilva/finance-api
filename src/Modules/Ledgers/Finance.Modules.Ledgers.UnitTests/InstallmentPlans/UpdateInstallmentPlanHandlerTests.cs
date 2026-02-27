using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.InstallmentPlans.UpdateInstallmentPlan;
using Finance.Modules.Ledgers.Domain;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.InstallmentPlans;

public sealed class UpdateInstallmentPlanHandlerTests
{
    [Fact]
    public async Task Handle_WithValidDescription_UpdatesPlan()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var account = Account.CreateCreditCard(
            tenantId,
            ledgerId,
            "Cartão",
            "123",
            10,
            20,
            Guid.NewGuid());

        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            account.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook original",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, plan.Id, Arg.Any<CancellationToken>())
            .Returns(plan);

        var categoryRepository = Substitute.For<ICategoryRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new UpdateInstallmentPlanHandler(
            installmentPlanRepository,
            categoryRepository,
            unitOfWork,
            currentTenant);

        var command = new UpdateInstallmentPlanCommand(plan.Id, Description: "Notebook atualizado");

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        plan.Description.Should().Be("Notebook atualizado");
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenPlanNotFound_ReturnsNotFoundError()
    {
        var tenantId = Guid.NewGuid();
        var planId = Guid.NewGuid();

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, planId, Arg.Any<CancellationToken>())
            .Returns((InstallmentPlan?)null);

        var categoryRepository = Substitute.For<ICategoryRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new UpdateInstallmentPlanHandler(
            installmentPlanRepository,
            categoryRepository,
            unitOfWork,
            currentTenant);

        var command = new UpdateInstallmentPlanCommand(planId, Description: "Test");

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("InstallmentPlan.NotFound");
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyDescription_ReturnsValidationError()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var account = Account.CreateCreditCard(
            tenantId,
            ledgerId,
            "Cartão",
            "123",
            10,
            20,
            Guid.NewGuid());

        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            account.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, plan.Id, Arg.Any<CancellationToken>())
            .Returns(plan);

        var categoryRepository = Substitute.For<ICategoryRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new UpdateInstallmentPlanHandler(
            installmentPlanRepository,
            categoryRepository,
            unitOfWork,
            currentTenant);

        var command = new UpdateInstallmentPlanCommand(plan.Id, Description: "   ");

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("InstallmentPlan.InvalidDescription");
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithFirstInstallmentBeforePurchase_ReturnsValidationError()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var account = Account.CreateCreditCard(
            tenantId,
            ledgerId,
            "Cartão",
            "123",
            10,
            20,
            Guid.NewGuid());

        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            account.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, plan.Id, Arg.Any<CancellationToken>())
            .Returns(plan);

        var categoryRepository = Substitute.For<ICategoryRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new UpdateInstallmentPlanHandler(
            installmentPlanRepository,
            categoryRepository,
            unitOfWork,
            currentTenant);

        var command = new UpdateInstallmentPlanCommand(
            plan.Id,
            PurchaseDate: new DateOnly(2026, 3, 1),
            FirstInstallmentDate: new DateOnly(2026, 2, 1));

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("InstallmentPlan.InvalidDates");
    }

    [Fact]
    public async Task Handle_WithInvalidTotalAmount_ReturnsValidationError()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var account = Account.CreateCreditCard(
            tenantId,
            ledgerId,
            "Cartão",
            "123",
            10,
            20,
            Guid.NewGuid());

        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            account.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, plan.Id, Arg.Any<CancellationToken>())
            .Returns(plan);

        var categoryRepository = Substitute.For<ICategoryRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new UpdateInstallmentPlanHandler(
            installmentPlanRepository,
            categoryRepository,
            unitOfWork,
            currentTenant);

        var command = new UpdateInstallmentPlanCommand(plan.Id, TotalAmount: 0);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("InstallmentPlan.Invalid");
        result.Error.Description.Should().Contain("Total amount");
    }

    [Fact]
    public async Task Handle_WithInvalidInstallmentCount_ReturnsValidationError()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var account = Account.CreateCreditCard(
            tenantId,
            ledgerId,
            "Cartão",
            "123",
            10,
            20,
            Guid.NewGuid());

        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            account.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, plan.Id, Arg.Any<CancellationToken>())
            .Returns(plan);

        var categoryRepository = Substitute.For<ICategoryRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new UpdateInstallmentPlanHandler(
            installmentPlanRepository,
            categoryRepository,
            unitOfWork,
            currentTenant);

        var command = new UpdateInstallmentPlanCommand(plan.Id, InstallmentCount: 1);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("InstallmentPlan.Invalid");
        result.Error.Description.Should().Contain("Installment count");
    }

    [Fact]
    public async Task Handle_WithArchivedCategory_ReturnsValidationError()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var account = Account.CreateCreditCard(
            tenantId,
            ledgerId,
            "Cartão",
            "123",
            10,
            20,
            Guid.NewGuid());

        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            account.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var categoryId = Guid.NewGuid();
        var category = Category.CreateCustom(tenantId, "Eletrônicos", "Notebook", CategoryType.Expense);
        category.Archive();

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, plan.Id, Arg.Any<CancellationToken>())
            .Returns(plan);

        var categoryRepository = Substitute.For<ICategoryRepository>();
        categoryRepository.FindByIdAsync(tenantId, categoryId, Arg.Any<CancellationToken>())
            .Returns(category);

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new UpdateInstallmentPlanHandler(
            installmentPlanRepository,
            categoryRepository,
            unitOfWork,
            currentTenant);

        var command = new UpdateInstallmentPlanCommand(plan.Id, CategoryId: categoryId);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Category.Archived");
    }

    [Fact]
    public async Task Handle_WithMultipleFields_UpdatesAllProvidedFields()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var account = Account.CreateCreditCard(
            tenantId,
            ledgerId,
            "Cartão",
            "123",
            10,
            20,
            Guid.NewGuid());

        var categoryId = Guid.NewGuid();
        var category = Category.CreateCustom(tenantId, "Eletrônicos", "Notebook", CategoryType.Expense);

        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            account.Id,
            InstallmentPlanKind.CreditCardPurchase,
            "Original",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var installmentPlanRepository = Substitute.For<IInstallmentPlanRepository>();
        installmentPlanRepository.FindByIdAsync(tenantId, plan.Id, Arg.Any<CancellationToken>())
            .Returns(plan);

        var categoryRepository = Substitute.For<ICategoryRepository>();
        categoryRepository.FindByIdAsync(tenantId, categoryId, Arg.Any<CancellationToken>())
            .Returns(category);

        var unitOfWork = Substitute.For<IUnitOfWork>();
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.GetRequiredTenantId().Returns(tenantId);

        var handler = new UpdateInstallmentPlanHandler(
            installmentPlanRepository,
            categoryRepository,
            unitOfWork,
            currentTenant);

        var command = new UpdateInstallmentPlanCommand(
            plan.Id,
            Description: "Novo descrição",
            CategoryId: categoryId,
            TotalAmount: 2400m,
            InstallmentCount: 6,
            PurchaseDate: new DateOnly(2026, 1, 15),
            FirstInstallmentDate: new DateOnly(2026, 2, 10));

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        plan.Description.Should().Be("Novo descrição");
        plan.CategoryId.Should().Be(categoryId);
        plan.TotalAmount.Should().Be(2400m);
        plan.InstallmentCount.Should().Be(6);
        plan.PurchaseDate.Should().Be(new DateOnly(2026, 1, 15));
        plan.FirstInstallmentDate.Should().Be(new DateOnly(2026, 2, 10));
    }
}

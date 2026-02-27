using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using FluentAssertions;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.Domain;

public sealed class InstallmentPlanTests
{
    [Fact]
    public void GetRemainingBalance_WithNoSettlements_ReturnsTotalAmount()
    {
        var plan = InstallmentPlan.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            InstallmentPlanKind.CreditCardPurchase,
            "Test",
            null,
            1000m,
            10,
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 2, 10));

        decimal remaining = plan.GetRemainingBalance(0m);

        remaining.Should().Be(1000m);
    }

    [Fact]
    public void GetRemainingBalance_WithPartialSettlement_ReturnsDifference()
    {
        var plan = InstallmentPlan.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            InstallmentPlanKind.DebtFinancing,
            "Test",
            null,
            1200m,
            12,
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 2, 10));

        decimal remaining = plan.GetRemainingBalance(400m);

        remaining.Should().Be(800m);
    }

    [Fact]
    public void IsFullySettled_WhenTotalSettledEqualsTotal_ReturnsTrue()
    {
        var plan = InstallmentPlan.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            InstallmentPlanKind.CreditCardPurchase,
            "Test",
            null,
            1000m,
            5,
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 2, 10));

        plan.IsFullySettled(1000m).Should().BeTrue();
    }

    [Fact]
    public void IsFullySettled_WhenTotalSettledExceedsTotal_ReturnsTrue()
    {
        var plan = InstallmentPlan.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            InstallmentPlanKind.CreditCardPurchase,
            "Test",
            null,
            1000m,
            5,
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 2, 10));

        plan.IsFullySettled(1050m).Should().BeTrue();
    }

    [Fact]
    public void Update_RaisesInstallmentPlanUpdatedDomainEvent()
    {
        var plan = InstallmentPlan.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            InstallmentPlanKind.CreditCardPurchase,
            "Original",
            null,
            1200m,
            12,
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 2, 10));

        plan.ClearDomainEvents();

        plan.Update(description: "Updated");

        plan.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<InstallmentPlanUpdatedDomainEvent>();
    }
}

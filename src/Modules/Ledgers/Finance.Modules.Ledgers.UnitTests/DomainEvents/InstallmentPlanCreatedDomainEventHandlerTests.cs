using Finance.Common.Application.EventBus;
using Finance.Modules.Ledgers.Application.DomainEvents;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using Finance.Modules.Ledgers.IntegrationEvents;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.DomainEvents;

public sealed class InstallmentPlanCreatedDomainEventHandlerTests
{
    [Fact]
    public async Task Handle_PublishesInstallmentPlanCreatedIntegrationEvent()
    {
        var tenantId = Guid.NewGuid();
        var ledgerId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        var plan = InstallmentPlan.Create(
            tenantId,
            ledgerId,
            accountId,
            InstallmentPlanKind.CreditCardPurchase,
            "Notebook",
            null,
            1200m,
            12,
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 3, 10));

        var domainEvent = new InstallmentPlanCreatedDomainEvent(plan);

        var eventBus = Substitute.For<IEventBus>();

        var handler = new InstallmentPlanCreatedDomainEventHandler(eventBus);

        await handler.Handle(domainEvent, CancellationToken.None);

        await eventBus.Received(1).PublishAsync(
            Arg.Is<InstallmentPlanCreatedIntegrationEvent>(e =>
                e.TenantId == tenantId && e.InstallmentPlanId == plan.Id),
            Arg.Any<CancellationToken>());
    }
}

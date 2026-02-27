using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.DomainEvents;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.DomainEvents;

public sealed class InstallmentPlanCreatedDomainEventHandlerTests
{
    [Fact]
    public async Task Handle_SendsGeneratePlannedTransactionsCommand()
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

        var domainEvent = new InstallmentPlanCreatedDomainEvent(plan.Id, plan.TenantId);

        var scopedTenantContext = Substitute.For<IScopedTenantContext>();
        var sender = Substitute.For<ISender>();
        var logger = NullLogger<InstallmentPlanCreatedDomainEventHandler>.Instance;

        sender
            .Send(Arg.Any<GeneratePlannedTransactionsForInstallmentPlanCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new GeneratePlannedTransactionsForInstallmentPlanResponse(12)));

        var handler = new InstallmentPlanCreatedDomainEventHandler(scopedTenantContext, sender, logger);

        await handler.Handle(domainEvent, CancellationToken.None);

        scopedTenantContext.Received(1).Set(tenantId);
        await sender.Received(1).Send(
            Arg.Is<GeneratePlannedTransactionsForInstallmentPlanCommand>(c => c.InstallmentPlanId == plan.Id),
            Arg.Any<CancellationToken>());
    }
}

using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using MediatR;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

internal sealed class InstallmentPlanCreatedDomainEventHandler(ISender sender) : IDomainEventHandler<InstallmentPlanCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((InstallmentPlanCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(InstallmentPlanCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await sender.Send(
            new GeneratePlannedTransactionsForInstallmentPlanCommand(domainEvent.InstallmentPlan.Id),
            cancellationToken);
    }
}

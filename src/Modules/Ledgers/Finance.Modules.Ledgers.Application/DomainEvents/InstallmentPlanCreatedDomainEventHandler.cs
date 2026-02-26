using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using MediatR;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

internal sealed class InstallmentPlanCreatedDomainEventHandler(ISender sender, IScopedTenantContext scopedTenantContext)
    : IDomainEventHandler<InstallmentPlanCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((InstallmentPlanCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(InstallmentPlanCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        // No Worker não há HTTP/tenant no contexto; define o tenant do plano para o escopo
        // para que o command handler e o DbContext (query filters) usem o tenant correto.
        scopedTenantContext.Set(domainEvent.InstallmentPlan.TenantId);

        await sender.Send(
            new GeneratePlannedTransactionsForInstallmentPlanCommand(domainEvent.InstallmentPlan.Id),
            cancellationToken);
    }
}

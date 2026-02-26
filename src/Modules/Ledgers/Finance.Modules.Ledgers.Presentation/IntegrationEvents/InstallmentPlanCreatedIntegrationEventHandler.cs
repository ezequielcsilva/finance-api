using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;
using Finance.Modules.Ledgers.IntegrationEvents;
using MediatR;

namespace Finance.Modules.Ledgers.Presentation.IntegrationEvents;

internal sealed class InstallmentPlanCreatedIntegrationEventHandler(
    IScopedTenantContext scopedTenantContext,
    ISender sender) : IIntegrationEventHandler<InstallmentPlanCreatedIntegrationEvent>
{
    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((InstallmentPlanCreatedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(InstallmentPlanCreatedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(integrationEvent.TenantId);

        await sender.Send(
            new GeneratePlannedTransactionsForInstallmentPlanCommand(integrationEvent.InstallmentPlanId),
            cancellationToken);
    }
}

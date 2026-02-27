using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;
using Finance.Modules.Ledgers.IntegrationEvents;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finance.Modules.Ledgers.Presentation.IntegrationEvents;

internal sealed class InstallmentPlanCreatedIntegrationEventHandler(
    IScopedTenantContext scopedTenantContext,
    ISender sender,
    ILogger<InstallmentPlanCreatedIntegrationEventHandler> logger) : IIntegrationEventHandler<InstallmentPlanCreatedIntegrationEvent>
{
    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((InstallmentPlanCreatedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(InstallmentPlanCreatedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        if (integrationEvent.TenantId == Guid.Empty || integrationEvent.InstallmentPlanId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "InstallmentPlanCreatedIntegrationEvent requires non-empty TenantId and InstallmentPlanId. " +
                $"Received TenantId={integrationEvent.TenantId}, InstallmentPlanId={integrationEvent.InstallmentPlanId}. " +
                "The inbox message content may be missing these properties (JSON deserialization returns Guid.Empty for missing fields).");
        }

        scopedTenantContext.Set(integrationEvent.TenantId);

        Result<GeneratePlannedTransactionsForInstallmentPlanResponse> result = await sender.Send(
            new GeneratePlannedTransactionsForInstallmentPlanCommand(integrationEvent.InstallmentPlanId),
            cancellationToken);

        if (result.IsFailure)
        {
            throw new InvalidOperationException(
                $"Failed to generate planned transactions for installment plan: {result.Error.Code} - {result.Error.Description}");
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Generated {GeneratedCount} planned transactions for installment plan {InstallmentPlanId} (tenant {TenantId})",
                result.Value.GeneratedCount,
                integrationEvent.InstallmentPlanId,
                integrationEvent.TenantId);
        }
    }
}

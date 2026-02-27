using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

/// <summary>
/// Padrão Evently: processamento intra-módulo via DomainEventHandler,
/// sem publicar IntegrationEvent. Remove pending e regenera planned transactions diretamente no pipeline de outbox.
/// </summary>
internal sealed class InstallmentPlanUpdatedDomainEventHandler(
    IScopedTenantContext scopedTenantContext,
    IPlannedTransactionRepository plannedTransactionRepository,
    ISender sender,
    ILogger<InstallmentPlanUpdatedDomainEventHandler> logger)
    : IDomainEventHandler<InstallmentPlanUpdatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((InstallmentPlanUpdatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(InstallmentPlanUpdatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(domainEvent.InstallmentPlan.TenantId);

        await plannedTransactionRepository.DeletePendingBySourceAsync(
            domainEvent.InstallmentPlan.TenantId,
            PlannedTransactionSourceType.InstallmentPlan,
            domainEvent.InstallmentPlan.Id,
            cancellationToken);

        Result<GeneratePlannedTransactionsForInstallmentPlanResponse> result = await sender.Send(
            new GeneratePlannedTransactionsForInstallmentPlanCommand(domainEvent.InstallmentPlan.Id),
            cancellationToken);

        if (result.IsFailure)
        {
            throw new InvalidOperationException(
                $"Failed to regenerate planned transactions for updated installment plan: {result.Error.Code} - {result.Error.Description}");
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Regenerated {GeneratedCount} planned transactions for updated installment plan {InstallmentPlanId} (tenant {TenantId})",
                result.Value.GeneratedCount,
                domainEvent.InstallmentPlan.Id,
                domainEvent.InstallmentPlan.TenantId);
        }
    }
}

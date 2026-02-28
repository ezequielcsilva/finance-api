using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

/// <summary>
/// Padrão Evently: processamento intra-módulo via DomainEventHandler,
/// sem publicar IntegrationEvent. Gera planned transactions diretamente no pipeline de outbox.
/// </summary>
internal sealed class InstallmentPlanCreatedDomainEventHandler(
    IScopedTenantContext scopedTenantContext,
    ISender sender,
    ILogger<InstallmentPlanCreatedDomainEventHandler> logger)
    : IDomainEventHandler<InstallmentPlanCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((InstallmentPlanCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(InstallmentPlanCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(domainEvent.TenantId);

        Result<GeneratePlannedTransactionsForInstallmentPlanResponse> result = await sender.Send(
            new GeneratePlannedTransactionsForInstallmentPlanCommand(domainEvent.InstallmentPlanId),
            cancellationToken).ConfigureAwait(false);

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
                domainEvent.InstallmentPlanId,
                domainEvent.TenantId);
        }
    }
}

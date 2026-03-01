using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Imports.Application.Abstractions.Data;
using Finance.Modules.Imports.IntegrationEvents;
using Microsoft.Extensions.Logging;

namespace Finance.Modules.Imports.Application.Imports.ConfirmImport;

internal sealed class ConfirmImportHandler(
    IEventBus eventBus,
    ICurrentTenant currentTenant,
    IImportJobRepository jobRepository,
    IImportStagingRepository stagingRepository,
    IUnitOfWork unitOfWork,
    ILogger<ConfirmImportHandler> logger) : ICommandHandler<ConfirmImportCommand>
{
    public async Task<Result> Handle(ConfirmImportCommand request, CancellationToken cancellationToken)
    {
        if (request.JobId == Guid.Empty)
        {
            return Result.Failure(Error.Validation("Import.Confirm.InvalidJobId", "JobId must be a valid GUID"));
        }

        Guid tenantId = currentTenant.GetRequiredTenantId();

        Domain.ImportJob? job = await jobRepository.FindByIdAsync(tenantId, request.JobId, cancellationToken);
        if (job is null)
        {
            return Result.Failure(Error.NotFound("Import.JobNotFound", "Import job not found"));
        }

        IReadOnlyList<Domain.ImportStaging> staging = await stagingRepository.ListByJobIdAsync(job.Id, cancellationToken);

        var items = staging
            .Where(s => !s.IsDuplicate)
            .Select(s => new ImportItemDto(
                s.OccurredAtUtc,
                s.Amount,
                string.IsNullOrWhiteSpace(s.Description) ? "Importação" : s.Description,
                s.CategoryId,
                s.Id.ToString()))
            .ToList();

        ImportDestinationType destType = job.IsAccount ? ImportDestinationType.Account : ImportDestinationType.Card;
        Guid destinationId = job.DestinationId;

        var evt = new ImportsConfirmedIntegrationEvent(
            tenantId,
            request.JobId,
            destType,
            destinationId,
            items,
            request.JobId.ToString());

        await eventBus.PublishAsync(evt, cancellationToken);

        job.Complete();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Imports - Confirmed job {JobId}, published {Count} items", request.JobId, items.Count);
        }

        return Result.Success();
    }
}

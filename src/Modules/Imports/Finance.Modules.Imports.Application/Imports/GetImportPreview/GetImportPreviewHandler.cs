using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Imports.Domain;

namespace Finance.Modules.Imports.Application.Imports.GetImportPreview;

internal sealed class GetImportPreviewHandler(
    IImportJobRepository jobRepository,
    IImportStagingRepository stagingRepository,
    ICurrentTenant currentTenant) : IQueryHandler<GetImportPreviewQuery, ImportPreviewResult?>
{
    public async Task<Result<ImportPreviewResult?>> Handle(GetImportPreviewQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        ImportJob? job = await jobRepository.FindByIdAsync(tenantId, request.JobId, cancellationToken);
        if (job is null)
        {
            return Result.Success<ImportPreviewResult?>(null);
        }

        IReadOnlyList<ImportStaging> staging = await stagingRepository.ListByJobIdAsync(job.Id, cancellationToken);

        var drafts = staging
            .Select(s => new ImportPreviewItem(
                s.Id,
                s.RowIndex,
                s.OccurredAtUtc,
                s.Amount,
                s.Description,
                s.IsDuplicate,
                s.RawLineJson))
            .ToList();

        int duplicatesCount = staging.Count(s => s.IsDuplicate);

        return Result.Success<ImportPreviewResult?>(new ImportPreviewResult(
            job.Id,
            job.OriginalFileHash,
            job.SourceKey,
            drafts,
            duplicatesCount));
    }
}

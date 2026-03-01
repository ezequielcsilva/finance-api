using System.Security.Cryptography;
using System.Text;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.Imports.Application.Abstractions.Data;
using Finance.Modules.Imports.Domain;

namespace Finance.Modules.Imports.Application.Imports.UploadImport;

internal sealed class UploadImportHandler(
    IImportJobRepository jobRepository,
    IImportStagingRepository stagingRepository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant,
    ICsvParser csvParser,
    IDedupHashService dedupHashService,
    IAccountExistenceValidator accountValidator,
    ICardExistenceValidator cardValidator) : ICommandHandler<UploadImportCommand, UploadImportResult>
{
    public async Task<Result<UploadImportResult>> Handle(UploadImportCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        if (string.IsNullOrWhiteSpace(request.SourceKey))
        {
            return Result.Failure<UploadImportResult>(Error.Validation("Import.SourceKeyRequired", "SourceKey is required"));
        }

        if (!request.AccountId.HasValue && !request.CardId.HasValue)
        {
            return Result.Failure<UploadImportResult>(Error.Validation("Import.DestinationRequired", "AccountId or CardId is required"));
        }

        if (request.AccountId.HasValue)
        {
            bool accountExists = await accountValidator.ExistsAsync(tenantId, request.AccountId.Value, cancellationToken);
            if (!accountExists)
            {
                return Result.Failure<UploadImportResult>(Error.NotFound("Account.NotFound", "Account not found"));
            }
        }
        else if (request.CardId.HasValue)
        {
            bool cardExists = await cardValidator.ExistsAsync(tenantId, request.CardId.Value, cancellationToken);
            if (!cardExists)
            {
                return Result.Failure<UploadImportResult>(Error.NotFound("Card.NotFound", "Card not found"));
            }
        }

        await using var ms = new MemoryStream();
        await request.Content.CopyToAsync(ms, cancellationToken);
        byte[] fileBytes = ms.ToArray();

        string originalFileHash = ComputeSha256Hex(fileBytes);

        CsvMapping mapping = await ResolveMappingAsync(tenantId, request.MappingId, cancellationToken);

        await using var parseStream = new MemoryStream(fileBytes);
        IReadOnlyList<CsvRow> rows = csvParser.Parse(parseStream, mapping);
        if (rows.Count == 0)
        {
            return Result.Failure<UploadImportResult>(Error.Validation("Import.NoRows", "File has no parseable rows"));
        }

        Guid destinationId = request.AccountId ?? request.CardId ?? Guid.Empty;
        var job = new ImportJob(
            Guid.NewGuid(),
            tenantId,
            request.FileName,
            request.AccountId,
            request.CardId,
            request.MappingId,
            request.SourceKey,
            originalFileHash,
            ImportJob.Statuses.Staging);

        await jobRepository.AddAsync(job, cancellationToken);

        var seenHashes = new Dictionary<string, Guid>();
        var stagingItems = new List<ImportStaging>();
        int duplicatesCount = 0;

        foreach (CsvRow row in rows)
        {
            string descriptionNormalized = NormalizeDescription(row.Description);
            string dedupHash = dedupHashService.Compute(destinationId, row.Date, row.Amount, descriptionNormalized);

            Guid? duplicateOfId = null;
            if (seenHashes.TryGetValue(dedupHash, out Guid firstId))
            {
                duplicateOfId = firstId;
                duplicatesCount++;
            }

            var staging = new ImportStaging(
                Guid.NewGuid(),
                job.Id,
                row.RowIndex,
                row.Date,
                row.Amount,
                row.Description,
                descriptionNormalized,
                null,
                duplicateOfId,
                dedupHash,
                row.RawLineJson);

            if (duplicateOfId is null)
            {
                seenHashes[dedupHash] = staging.Id;
            }

            stagingItems.Add(staging);
        }

        await stagingRepository.AddRangeAsync(stagingItems, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new UploadImportResult(job.Id, originalFileHash, rows.Count, duplicatesCount));
    }

    private static string ComputeSha256Hex(byte[] data)
    {
        byte[] hash = SHA256.HashData(data);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static string NormalizeDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return string.Empty;
        }

        return string.Join(" ", description.Trim().ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private async Task<CsvMapping> ResolveMappingAsync(Guid tenantId, Guid? mappingId, CancellationToken cancellationToken)
    {
        if (mappingId.HasValue)
        {
            ImportMapping? mapping = await jobRepository.FindMappingAsync(tenantId, mappingId.Value, cancellationToken);
            if (mapping is not null)
            {
                return new CsvMapping(mapping.DateColumn, mapping.AmountColumn, mapping.DescriptionColumn);
            }
        }

        return new CsvMapping(null, null, null);
    }
}

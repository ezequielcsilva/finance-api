using Finance.Modules.Imports.Domain;

namespace Finance.Modules.Imports.Application.Imports;

public interface IImportJobRepository
{
    Task AddAsync(ImportJob job, CancellationToken cancellationToken = default);

    Task<ImportJob?> FindByIdAsync(Guid tenantId, Guid jobId, CancellationToken cancellationToken = default);

    Task<ImportMapping?> FindMappingAsync(Guid tenantId, Guid mappingId, CancellationToken cancellationToken = default);
}

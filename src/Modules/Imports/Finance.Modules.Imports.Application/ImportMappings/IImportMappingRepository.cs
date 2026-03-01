using Finance.Modules.Imports.Domain;

namespace Finance.Modules.Imports.Application.ImportMappings;

public interface IImportMappingRepository
{
    Task<IReadOnlyList<ImportMapping>> GetAllByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);

    Task<ImportMapping?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);

    Task<ImportMapping?> GetBySourceKeyAsync(Guid tenantId, string sourceKey, CancellationToken cancellationToken = default);

    Task AddAsync(ImportMapping mapping, CancellationToken cancellationToken = default);
}

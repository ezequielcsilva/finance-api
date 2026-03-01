using Finance.Modules.Imports.Domain;

namespace Finance.Modules.Imports.Application.Imports;

public interface IImportStagingRepository
{
    Task AddRangeAsync(IEnumerable<ImportStaging> items, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ImportStaging>> ListByJobIdAsync(Guid jobId, CancellationToken cancellationToken = default);
}

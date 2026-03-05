using Finance.Modules.Tenancy.Domain.Plans;

namespace Finance.Modules.Tenancy.Application.Abstractions.Data;

public interface IPlanRepository
{
    Task<Plan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Plan?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Plan>> GetActivePlansAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Plan>> GetAllPlansAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Plan plan, PlanEntitlements entitlements, CancellationToken cancellationToken = default);
}

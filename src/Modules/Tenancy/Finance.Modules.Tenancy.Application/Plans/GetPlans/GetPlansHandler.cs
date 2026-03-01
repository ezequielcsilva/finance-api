using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;

namespace Finance.Modules.Tenancy.Application.Plans.GetPlans;

internal sealed class GetPlansHandler(IPlanRepository planRepository) : IQueryHandler<GetPlansQuery, IReadOnlyList<PlanDto>>
{
    public async Task<Result<IReadOnlyList<PlanDto>>> Handle(GetPlansQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<Domain.Plans.Plan> plans = await planRepository.GetActivePlansAsync(cancellationToken);
        IReadOnlyList<PlanDto> result = plans.Select(p => new PlanDto(p.Id, p.Code, p.Name, p.SortOrder)).ToList();
        return Result.Success(result);
    }
}

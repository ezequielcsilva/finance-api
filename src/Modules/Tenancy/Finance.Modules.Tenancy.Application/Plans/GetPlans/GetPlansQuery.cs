using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Plans.GetPlans;

public sealed record GetPlansQuery : IQuery<IReadOnlyList<PlanDto>>;

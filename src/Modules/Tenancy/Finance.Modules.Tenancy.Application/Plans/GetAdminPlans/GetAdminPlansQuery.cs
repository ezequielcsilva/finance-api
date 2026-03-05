using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Plans.GetAdminPlans;

public sealed record GetAdminPlansQuery : IQuery<IReadOnlyList<AdminPlanDto>>;

namespace Finance.Modules.Tenancy.Application.Plans.GetPlans;

public sealed record PlanDto(Guid Id, string Code, string Name, int SortOrder);

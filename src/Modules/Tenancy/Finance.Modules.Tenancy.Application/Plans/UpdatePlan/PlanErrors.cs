using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Application.Plans.UpdatePlan;

internal static class PlanErrors
{
    public static Error NotFound(Guid planId) =>
        Error.NotFound($"Plan {planId} not found.", "Plan.NotFound");
}

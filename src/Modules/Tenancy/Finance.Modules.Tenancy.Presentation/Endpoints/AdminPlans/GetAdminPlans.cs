using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Plans.GetAdminPlans;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints.AdminPlans;

internal sealed class GetAdminPlans : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("tenancy/admin/plans", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetAdminPlansQuery(), cancellationToken);
            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithName("GetAdminPlans")
        .WithSummary("List all plans (admin)")
        .WithDescription("Lista todos os planos, incluindo inativos. Requer platform-admin.")
        .Produces<IReadOnlyList<AdminPlanDto>>(StatusCodes.Status200OK)
        .RequireAuthorization(AuthorizationPolicies.PlatformAdmin)
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags(Tags.Tenants);
    }
}

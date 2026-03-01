using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Plans.GetPlans;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class GetPlans : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("tenancy/plans", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<PlanDto>> result = await sender.Send(new GetPlansQuery(), cancellationToken);
            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithName("GetPlans")
        .WithSummary("List plans")
        .WithDescription("Lista planos ativos visíveis para upgrade.")
        .Produces<IReadOnlyList<PlanDto>>(StatusCodes.Status200OK)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Tenants);
    }
}

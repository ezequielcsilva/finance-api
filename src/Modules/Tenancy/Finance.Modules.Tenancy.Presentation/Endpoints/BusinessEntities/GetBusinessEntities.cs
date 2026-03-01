using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.BusinessEntities.GetBusinessEntities;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints.BusinessEntities;

internal sealed class GetBusinessEntities : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("tenancy/business-entities", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetBusinessEntitiesQuery(), cancellationToken);
            return result.Match(
                data => Results.Ok(data),
                ApiResults.Problem);
        })
        .WithName("GetBusinessEntities")
        .WithSummary("List business entities")
        .WithDescription("Returns all business entities (PJ) for the current tenant.")
        .Produces<IReadOnlyList<BusinessEntityDto>>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Tenants);
    }
}

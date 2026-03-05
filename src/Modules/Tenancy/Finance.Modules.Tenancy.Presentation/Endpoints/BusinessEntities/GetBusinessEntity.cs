using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.BusinessEntities.GetBusinessEntities;
using Finance.Modules.Tenancy.Application.BusinessEntities.GetBusinessEntity;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints.BusinessEntities;

internal sealed class GetBusinessEntity : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("tenancy/business-entities/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<BusinessEntityDto?> result = await sender.Send(new GetBusinessEntityQuery(id), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("GetBusinessEntity")
        .WithSummary("Get business entity by id")
        .WithDescription("Retorna detalhes da empresa PJ (id, name, document, isActive, createdAtUtc, updatedAtUtc).")
        .Produces<BusinessEntityDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Tenants);
    }
}

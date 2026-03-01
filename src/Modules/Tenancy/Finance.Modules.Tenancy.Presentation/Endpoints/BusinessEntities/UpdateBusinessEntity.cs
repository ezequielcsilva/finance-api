using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.BusinessEntities.UpdateBusinessEntity;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints.BusinessEntities;

internal sealed class UpdateBusinessEntity : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("tenancy/business-entities/{id:guid}", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new UpdateBusinessEntityCommand(id, request.Name, request.Document, request.IsActive),
                cancellationToken);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("UpdateBusinessEntity")
        .WithSummary("Update business entity (PJ)")
        .WithDescription("Updates a business entity. Name, document, and isActive can be patched.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public string? Name { get; init; }

        public string? Document { get; init; }

        public bool? IsActive { get; init; }
    }
}

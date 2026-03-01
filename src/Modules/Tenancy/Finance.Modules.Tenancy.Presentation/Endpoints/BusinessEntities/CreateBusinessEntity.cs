using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.BusinessEntities.CreateBusinessEntity;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints.BusinessEntities;

internal sealed class CreateBusinessEntity : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("tenancy/business-entities", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateBusinessEntityCommand(request.Name, request.Document),
                cancellationToken);

            return result.Match(
                id => Results.Created($"/api/v1/tenancy/business-entities/{id}", new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateBusinessEntity")
        .WithSummary("Create business entity (PJ)")
        .WithDescription("Creates a business entity (PJ) and automatically provisions its Cash ledger.")
        .Produces<object>(StatusCodes.Status201Created, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;

        public string? Document { get; init; }
    }
}

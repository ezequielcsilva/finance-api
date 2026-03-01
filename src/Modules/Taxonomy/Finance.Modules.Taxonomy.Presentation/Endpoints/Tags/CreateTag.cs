using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Taxonomy.Application.Tags.CreateTag;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Taxonomy.Presentation.Endpoints.Tags;

internal sealed class CreateTag : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("taxonomy/tags", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(new CreateTagCommand(request.Name), cancellationToken);
            return result.Match(id => Results.Created($"/api/v1/taxonomy/tags/{id}", new { Id = id }), ApiResults.Problem);
        })
        .WithName("TaxonomyCreateTag")
        .WithSummary("Create tag")
        .WithDescription("Creates a tag for the tenant.")
        .Produces<object>(StatusCodes.Status201Created, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(TaxonomyTags.Taxonomy);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;
    }
}

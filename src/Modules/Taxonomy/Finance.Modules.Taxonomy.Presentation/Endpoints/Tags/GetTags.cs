using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Taxonomy.Application.Tags.GetTags;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Taxonomy.Presentation.Endpoints.Tags;

internal sealed class GetTags : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("taxonomy/tags", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<TagResponse>> result = await sender.Send(new GetTagsQuery(), cancellationToken);
            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithName("TaxonomyGetTags")
        .WithSummary("List tags")
        .WithDescription("Returns all tags for the tenant.")
        .Produces<IReadOnlyList<TagResponse>>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(TaxonomyTags.Taxonomy);
    }
}

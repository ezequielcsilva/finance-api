using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Taxonomy.Application.Tags.GetTag;
using Finance.Modules.Taxonomy.Application.Tags.GetTags;
using Finance.Modules.Taxonomy.Presentation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Taxonomy.Presentation.Endpoints.Tags;

internal sealed class GetTag : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("taxonomy/tags/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<TagResponse?> result = await sender.Send(new GetTagQuery(id), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("TaxonomyGetTag")
        .WithSummary("Get tag by id")
        .WithDescription("Retorna detalhes da tag (id, name).")
        .Produces<TagResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(TaxonomyTags.Taxonomy);
    }
}

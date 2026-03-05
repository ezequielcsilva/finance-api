using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Taxonomy.Application.Categories.GetCategories;
using Finance.Modules.Taxonomy.Application.Categories.GetCategory;
using Finance.Modules.Taxonomy.Presentation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Taxonomy.Presentation.Endpoints.Categories;

internal sealed class GetCategory : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("taxonomy/categories/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<CategoryResponse?> result = await sender.Send(new GetCategoryQuery(id), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("TaxonomyGetCategory")
        .WithSummary("Get category by id")
        .WithDescription("Retorna detalhes da categoria (id, group, name, type, displayGroup, displayName, isSystem, isArchived).")
        .Produces<CategoryResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(TaxonomyTags.Taxonomy);
    }
}

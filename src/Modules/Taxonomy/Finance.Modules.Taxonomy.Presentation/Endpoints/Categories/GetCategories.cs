using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Taxonomy.Application.Categories.GetCategories;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Taxonomy.Presentation.Endpoints.Categories;

internal sealed class GetCategories : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("taxonomy/categories", async (ISender sender, CancellationToken cancellationToken, [FromQuery] bool includeArchived = false) =>
        {
            Result<IReadOnlyList<CategoryResponse>> result = await sender.Send(new GetCategoriesQuery(includeArchived), cancellationToken);
            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithName("TaxonomyGetCategories")
        .WithSummary("List categories")
        .WithDescription("Returns all categories for the tenant, optionally including archived.")
        .Produces<IReadOnlyList<CategoryResponse>>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(TaxonomyTags.Taxonomy);
    }
}

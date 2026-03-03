using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Modules.Taxonomy.Domain.Categories;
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
        app.MapGet("taxonomy/categories", async (ISender sender, CancellationToken cancellationToken, [FromQuery] string type, [FromQuery] bool includeArchived = false) =>
        {
            if (string.IsNullOrEmpty(type) || !Enum.TryParse<CategoryType>(type, true, out CategoryType categoryType))
            {
                return Results.BadRequest("Query parameter 'type' is required and must be one of: Income, Expense.");
            }
            Result<IReadOnlyList<CategoryResponse>> result = await sender.Send(new GetCategoriesQuery(categoryType, includeArchived), cancellationToken);
            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithName("TaxonomyGetCategories")
        .WithSummary("List categories")
        .WithDescription("Returns categories for the tenant. ?type=Income|Expense is required (Expense covers both account and credit card). ?includeArchived=true includes archived.")
        .Produces<IReadOnlyList<CategoryResponse>>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(TaxonomyTags.Taxonomy);
    }
}

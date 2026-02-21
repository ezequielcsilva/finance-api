using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledger.Application.Categories.GetCategories;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledger.Presentation.Endpoints;

internal sealed class GetCategories : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("categories", async (bool? includeArchived, IGetCategoriesHandler handler, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<CategoryResponse>> result = await handler.Handle(
                new GetCategoriesQuery(includeArchived ?? false),
                cancellationToken);

            return result.Match(
                categories => Results.Ok(categories),
                ApiResults.Problem);
        })
        .WithName("GetCategories")
        .WithSummary("List tenant categories")
        .WithDescription("Returns system and custom categories. Use Accept-Language for localization (pt-BR, en-US). The includeArchived parameter includes archived categories.")
        .Produces<IReadOnlyList<CategoryResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization()
        .WithTags(Tags.Ledger);
    }
}

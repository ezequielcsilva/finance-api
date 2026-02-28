using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Categories.GetCategories;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Categories;

internal sealed class GetCategories : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("categories", async (bool? includeArchived, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<CategoryResponse>> result = await sender.Send(
                new GetCategoriesQuery(includeArchived ?? false),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                categories => Results.Ok(categories),
                ApiResults.Problem);
        })
        .WithName("GetCategories")
        .WithSummary("List tenant categories")
        .WithDescription("Returns system and custom categories. Use Accept-Language for localization (pt-BR, en-US). The includeArchived parameter includes archived categories.")
        .Produces<IReadOnlyList<CategoryResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}

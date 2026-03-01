using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Taxonomy.Application.Categories.CreateCategory;
using Finance.Modules.Taxonomy.Domain.Categories;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Taxonomy.Presentation.Endpoints.Categories;

internal sealed class CreateCategory : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("taxonomy/categories", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateCategoryCommand(request.Group, request.Name, request.Type),
                cancellationToken);

            return result.Match(
                id => Results.Created($"/api/v1/taxonomy/categories/{id}", new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("TaxonomyCreateCategory")
        .WithSummary("Create custom category")
        .WithDescription("Creates a custom (non-system) category for the tenant.")
        .Produces<object>(StatusCodes.Status201Created, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(TaxonomyTags.Taxonomy);
    }

    internal sealed class Request
    {
        public string Group { get; init; } = string.Empty;

        public string Name { get; init; } = string.Empty;

        public CategoryType Type { get; init; } = CategoryType.Expense;
    }
}

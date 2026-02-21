using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledger.Application.Categories.UpdateCategory;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledger.Presentation.Endpoints;

internal sealed class UpdateCategory : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("categories/{id:guid}", async (Guid id, Request request, IUpdateCategoryHandler handler, CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(
                new UpdateCategoryCommand(id, request.Group, request.Name, request.IsArchived),
                cancellationToken);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("UpdateCategory")
        .WithSummary("Update or archive category")
        .WithDescription("Updates Group/Name or archives a custom category. System categories cannot be modified.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization()
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public string? Group { get; init; }

        public string? Name { get; init; }

        public bool? IsArchived { get; init; }
    }
}

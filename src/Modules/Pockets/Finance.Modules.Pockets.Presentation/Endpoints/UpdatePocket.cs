using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Pockets.Application.Pockets.UpdatePocket;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Pockets.Presentation.Endpoints;

internal sealed class UpdatePocketEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("pockets/{id:guid}", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(
                new UpdatePocketCommand(
                    id,
                    request.Name,
                    request.Description,
                    request.Color,
                    request.Icon,
                    request.TargetAmount,
                    request.TargetDate),
                cancellationToken);

            return result.Match(() => Results.NoContent(), ApiResults.Problem);
        })
        .WithName("UpdatePocket")
        .WithSummary("Update pocket")
        .WithDescription("Updates pocket metadata (name, description, color, icon, targetAmount, targetDate).")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Pockets);
    }

    internal sealed class Request
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public string? Color { get; init; }
        public string? Icon { get; init; }
        public decimal? TargetAmount { get; init; }
        public DateOnly? TargetDate { get; init; }
    }
}

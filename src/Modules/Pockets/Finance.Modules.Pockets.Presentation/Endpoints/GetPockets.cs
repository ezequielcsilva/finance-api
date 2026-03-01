using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Pockets.Application.Pockets.GetPockets;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Pockets.Presentation.Endpoints;

internal sealed class GetPocketsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("pockets", async ([FromQuery] Guid? ledgerId, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<PocketDto>> result = await sender.Send(new GetPocketsQuery(ledgerId), cancellationToken);
            if (result.IsFailure)
            {
                return ApiResults.Problem(result);
            }
            return Results.Ok(result.Value);
        })
        .WithName("GetPockets")
        .WithSummary("List pockets")
        .WithDescription("Returns all pockets for the tenant, optionally filtered by ledger.")
        .Produces<IReadOnlyList<PocketDto>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Pockets);
    }
}

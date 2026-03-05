using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Pockets.Application.Pockets.GetPocket;
using Finance.Modules.Pockets.Application.Pockets.GetPockets;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Pockets.Presentation.Endpoints;

internal sealed class GetPocketEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("pockets/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<PocketDto?> result = await sender.Send(new GetPocketQuery(id), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("GetPocket")
        .WithSummary("Get pocket by id")
        .WithDescription("Retorna detalhes do pocket (id, ledgerId, accountId, name, description, color, icon, targetAmount, targetDate, isActive, isArchived, balance, createdAtUtc).")
        .Produces<PocketDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Pockets);
    }
}

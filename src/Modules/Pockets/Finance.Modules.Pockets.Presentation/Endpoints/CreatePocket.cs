using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Pockets.Application.Pockets.CreatePocket;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Pockets.Presentation.Endpoints;

internal sealed class CreatePocketEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("pockets", async (CreatePocketRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<CreatePocketResult> result = await sender.Send(new CreatePocketCommand(
                request.LedgerId,
                request.FundingAccountId,
                request.Name,
                request.Description,
                request.Color,
                request.Icon,
                request.TargetAmount,
                request.TargetDate), cancellationToken);

            if (result.IsFailure)
            {
                return ApiResults.Problem(result);
            }
            return Results.Created($"/api/v1/pockets/{result.Value.PocketId}", new { pocketId = result.Value.PocketId, accountId = result.Value.AccountId });
        })
        .WithName("CreatePocket")
        .WithSummary("Create a pocket (cofrinho)")
        .WithDescription("Creates a pocket with a linked Pocket Account in Cash. Funding account must be Checking/Savings/Investment.")
        .Produces(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Pockets);
    }
}

internal sealed record CreatePocketRequest(
    Guid LedgerId,
    Guid FundingAccountId,
    string Name,
    string? Description,
    string? Color,
    string? Icon,
    decimal? TargetAmount,
    DateOnly? TargetDate);

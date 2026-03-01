using System.Text.Json;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Pockets.Application.Pockets;
using Finance.Modules.Pockets.Application.Pockets.WithdrawPocket;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Pockets.Presentation.Endpoints;

internal sealed class WithdrawPocketEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("pockets/{id:guid}/withdraw", async (
            Guid id,
            [FromBody] WithdrawPocketRequest request,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            ISender sender,
            IIdempotencyKeyStore idempotencyStore,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
            {
                return Results.Problem(statusCode: 400, detail: "Idempotency-Key header is required for pocket withdraw");
            }

            string scope = "pocket_withdraw";
            string? cached = await idempotencyStore.GetCachedResponseJsonAsync(idempotencyKey, scope, cancellationToken);
            if (cached is not null)
            {
                return Results.Json(JsonSerializer.Deserialize<object>(cached), statusCode: 200);
            }

            WithdrawPocketCommand command = new(id, request.Amount, request.OccurredAtUtc, request.Description, idempotencyKey, scope);
            Result<WithdrawPocketResult> result = await sender.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                return ApiResults.Problem(result);
            }

            return Results.Accepted($"/api/v1/pockets/{id}", new { requestId = result.Value.RequestId });
        })
        .WithName("WithdrawPocket")
        .WithSummary("Withdraw from pocket")
        .WithDescription("Publishes withdraw request. Cash module creates the transfer asynchronously. Requires Idempotency-Key header.")
        .Produces<object>(StatusCodes.Status202Accepted)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Pockets);
    }
}

internal sealed record WithdrawPocketRequest(decimal Amount, DateTime OccurredAtUtc, string? Description);

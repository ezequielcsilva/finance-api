using Finance.Common.Application.Auth;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class AuthRefresh : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/refresh", async (
            [FromBody] RefreshRequest body,
            IRefreshTokenService refreshTokenService,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(body.RefreshToken))
            {
                return Results.BadRequest(new { error = "invalid_request", error_description = "Corpo da requisição inválido." });
            }

            TokenExchangeResult result = await refreshTokenService.RefreshAsync(body, cancellationToken).ConfigureAwait(false);

            return Results.Json(result.Body, statusCode: result.StatusCode);
        })
        .Accepts<RefreshRequest>("application/json")
        .WithName("AuthRefresh")
        .WithSummary("Refresh token")
        .WithDescription("Renova access_token e refresh_token usando o refresh_token atual.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<object>(StatusCodes.Status400BadRequest)
        .Produces<object>(StatusCodes.Status401Unauthorized)
        .AllowAnonymous()
        .WithTags("Auth");
    }
}

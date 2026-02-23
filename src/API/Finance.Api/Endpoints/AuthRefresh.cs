using System.Text.Json.Serialization;
using Finance.Common.Application.Auth;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class AuthRefresh : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/refresh", async (
            HttpContext context,
            IRefreshTokenService refreshTokenService,
            CancellationToken cancellationToken) =>
        {
            AuthRefreshRequestBody? body = await context.Request.ReadFromJsonAsync<AuthRefreshRequestBody>(cancellationToken);
            if (body is null)
            {
                return Results.BadRequest(new { error = "invalid_request", error_description = "Corpo da requisição inválido." });
            }

            TokenExchangeResult result = await refreshTokenService.RefreshAsync(
                new RefreshRequest(body.RefreshToken ?? string.Empty),
                cancellationToken);

            return Results.Json(result.Body, statusCode: result.StatusCode);
        })
        .WithName("AuthRefresh")
        .WithSummary("Refresh token")
        .WithDescription("Renova access_token e refresh_token usando o refresh_token atual.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<object>(StatusCodes.Status400BadRequest)
        .Produces<object>(StatusCodes.Status401Unauthorized)
        .AllowAnonymous()
        .WithTags("Auth");
    }

    private sealed record AuthRefreshRequestBody(
        [property: JsonPropertyName("refresh_token")] string? RefreshToken);
}

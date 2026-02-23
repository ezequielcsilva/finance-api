using System.Text.Json.Serialization;
using Finance.Common.Application.Auth;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class AuthLogout : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/logout", async (
            HttpContext context,
            ILogoutService logoutService,
            CancellationToken cancellationToken) =>
        {
            AuthLogoutRequestBody? body = await context.Request.ReadFromJsonAsync<AuthLogoutRequestBody>(cancellationToken);
            if (body is null)
            {
                return Results.BadRequest(new { error = "invalid_request", error_description = "Corpo da requisição inválido." });
            }

            LogoutResult result = await logoutService.LogoutAsync(
                new LogoutRequest(body.RefreshToken ?? string.Empty),
                cancellationToken);

            return Results.Json(result.Body, statusCode: result.StatusCode);
        })
        .WithName("AuthLogout")
        .WithSummary("Logout")
        .WithDescription("Revoga o refresh token no IdP.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<object>(StatusCodes.Status400BadRequest)
        .AllowAnonymous()
        .WithTags("Auth");
    }

    private sealed record AuthLogoutRequestBody(
        [property: JsonPropertyName("refresh_token")] string? RefreshToken);
}

using Finance.Common.Application.Auth;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class AuthLogout : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/logout", async (
            [FromBody] LogoutRequest body,
            ILogoutService logoutService,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(body.RefreshToken))
            {
                return Results.BadRequest(new { error = "invalid_request", error_description = "Corpo da requisição inválido." });
            }

            LogoutResult result = await logoutService.LogoutAsync(body, cancellationToken).ConfigureAwait(false);

            return Results.Json(result.Body, statusCode: result.StatusCode);
        })
        .Accepts<LogoutRequest>("application/json")
        .WithName("AuthLogout")
        .WithSummary("Logout")
        .WithDescription("Revoga o refresh token no IdP.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<object>(StatusCodes.Status400BadRequest)
        .AllowAnonymous()
        .WithTags("Auth");
    }
}

using System.Text.Json.Serialization;
using Finance.Common.Application.Auth;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class AuthLogin : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/login", async (
            HttpContext context,
            ILoginService loginService,
            CancellationToken cancellationToken) =>
        {
            AuthLoginRequestBody? body = await context.Request.ReadFromJsonAsync<AuthLoginRequestBody>(cancellationToken);
            if (body is null)
            {
                return Results.BadRequest(new { error = "invalid_request", error_description = "Corpo da requisição inválido." });
            }

            TokenExchangeResult result = await loginService.LoginAsync(
                new LoginRequest(body.Username ?? string.Empty, body.Password ?? string.Empty),
                cancellationToken);

            return Results.Json(result.Body, statusCode: result.StatusCode);
        })
        .WithName("AuthLogin")
        .WithSummary("Login")
        .WithDescription("Autentica com username e password. Retorna access_token e refresh_token. Fluxo ROPC (Resource Owner Password Credentials).")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<object>(StatusCodes.Status400BadRequest)
        .Produces<object>(StatusCodes.Status401Unauthorized)
        .AllowAnonymous()
        .WithTags("Auth");
    }

    private sealed record AuthLoginRequestBody(
        [property: JsonPropertyName("username")] string? Username,
        [property: JsonPropertyName("password")] string? Password);
}

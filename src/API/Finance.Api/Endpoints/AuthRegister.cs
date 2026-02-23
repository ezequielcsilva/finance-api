using System.Text.Json.Serialization;
using Finance.Common.Application.Auth;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class AuthRegister : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/register", async (
            HttpContext context,
            IRegisterService registerService,
            CancellationToken cancellationToken) =>
        {
            AuthRegisterRequestBody? body = await context.Request.ReadFromJsonAsync<AuthRegisterRequestBody>(cancellationToken);
            if (body is null)
            {
                return Results.BadRequest(new { error = "invalid_request", error_description = "Corpo da requisição inválido." });
            }

            TokenExchangeResult result = await registerService.RegisterAsync(
                new RegisterRequest(
                    body.Email ?? string.Empty,
                    body.Password ?? string.Empty,
                    body.FirstName,
                    body.LastName),
                cancellationToken);

            return Results.Json(result.Body, statusCode: result.StatusCode);
        })
        .WithName("AuthRegister")
        .WithSummary("Registro")
        .WithDescription("Cria novo usuário no IdP e retorna access_token e refresh_token (login automático).")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<object>(StatusCodes.Status400BadRequest)
        .Produces<object>(StatusCodes.Status409Conflict)
        .AllowAnonymous()
        .WithTags("Auth");
    }

    private sealed record AuthRegisterRequestBody(
        [property: JsonPropertyName("email")] string? Email,
        [property: JsonPropertyName("password")] string? Password,
        [property: JsonPropertyName("firstName")] string? FirstName,
        [property: JsonPropertyName("lastName")] string? LastName);
}

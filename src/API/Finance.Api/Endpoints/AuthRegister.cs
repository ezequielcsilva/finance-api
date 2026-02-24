using Finance.Common.Application.Auth;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class AuthRegister : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/register", async (
            [FromBody] RegisterRequest? body,
            IRegisterService registerService,
            CancellationToken cancellationToken) =>
        {
            if (body is null || string.IsNullOrWhiteSpace(body.Email) || string.IsNullOrWhiteSpace(body.Password))
            {
                return Results.BadRequest(new { error = "invalid_request", error_description = "Corpo da requisição inválido." });
            }

            TokenExchangeResult result = await registerService.RegisterAsync(body, cancellationToken);

            return Results.Json(result.Body, statusCode: result.StatusCode);
        })
        .Accepts<RegisterRequest>("application/json")
        .WithName("AuthRegister")
        .WithSummary("Registro")
        .WithDescription("Cria novo usuário no IdP e retorna access_token e refresh_token (login automático).")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<object>(StatusCodes.Status400BadRequest)
        .Produces<object>(StatusCodes.Status409Conflict)
        .AllowAnonymous()
        .WithTags("Auth");
    }
}

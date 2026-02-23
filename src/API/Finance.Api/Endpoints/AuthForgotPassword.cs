using System.Text.Json.Serialization;
using Finance.Common.Application.Auth;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class AuthForgotPassword : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/forgot-password", async (
            HttpContext context,
            IForgotPasswordService forgotPasswordService,
            CancellationToken cancellationToken) =>
        {
            AuthForgotPasswordRequestBody? body = await context.Request.ReadFromJsonAsync<AuthForgotPasswordRequestBody>(cancellationToken);
            if (body is null)
            {
                return Results.BadRequest(new { error = "invalid_request", error_description = "Corpo da requisição inválido." });
            }

            ForgotPasswordResult result = await forgotPasswordService.RequestAsync(
                new ForgotPasswordRequest(body.Email ?? string.Empty),
                cancellationToken);

            return Results.Json(result.Body, statusCode: result.StatusCode);
        })
        .WithName("AuthForgotPassword")
        .WithSummary("Solicitar reset de senha")
        .WithDescription("Envia email para o endereço informado com link para redefinir a senha. Keycloak gerencia o envio do email.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<object>(StatusCodes.Status400BadRequest)
        .AllowAnonymous()
        .WithTags("Auth");
    }

    private sealed record AuthForgotPasswordRequestBody(
        [property: JsonPropertyName("email")] string? Email);
}

using Finance.Common.Application.Auth;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class ExchangeAuthCode : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/callback", async (
            HttpContext context,
            IOAuthTokenExchangeService tokenExchange,
            CancellationToken cancellationToken) =>
        {
            ExchangeAuthCodeRequestBody? body = await context.Request.ReadFromJsonAsync<ExchangeAuthCodeRequestBody>(cancellationToken);
            if (body is null)
            {
                return Results.BadRequest(new { error = "invalid_request", error_description = "Corpo da requisição inválido." });
            }

            TokenExchangeResult result = await tokenExchange.ExchangeAsync(
                new ExchangeAuthCodeRequest(body.Code, body.RedirectUri ?? string.Empty, body.CodeVerifier),
                cancellationToken);

            return Results.Json(result.Body, statusCode: result.StatusCode);
        })
        .WithName("ExchangeAuthCode")
        .WithSummary("Trocar código de autorização por token")
        .WithDescription("Troca o código OAuth2 retornado pelo Keycloak (após login ou registro) por access_token. Usado pelo frontend no fluxo Authorization Code + PKCE.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<object>(StatusCodes.Status400BadRequest)
        .AllowAnonymous()
        .WithTags("Auth");
    }

    private sealed record ExchangeAuthCodeRequestBody(string Code, string? RedirectUri, string? CodeVerifier);
}

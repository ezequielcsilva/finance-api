using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Tenancy.Application.Billing;
using Finance.Modules.Tenancy.Presentation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints.Billing;

/// <summary>
/// Webhook Stripe. Lê body bruto (sem model binding) para verificação de assinatura.
/// Rota: POST /tenancy/billing/webhooks/stripe
/// </summary>
internal sealed class StripeWebhookEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("tenancy/billing/webhooks/stripe", async (HttpContext context, IEnumerable<IBillingWebhookHandler> handlers, CancellationToken cancellationToken) =>
        {
            context.Request.EnableBuffering();
            Stream body = context.Request.Body;
            body.Position = 0;

            var headers = new Dictionary<string, string>();
            foreach (var (key, value) in context.Request.Headers)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    headers[key] = value!;
                }
            }

            IBillingWebhookHandler? handler = handlers.FirstOrDefault(h => h.ProviderKey == "stripe");
            if (handler is null)
            {
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            var result = await handler.HandleAsync(body, headers, cancellationToken);

            return result.IsSuccess ? Results.Ok() : Results.BadRequest();
        })
        .WithName("StripeWebhook")
        .WithSummary("Stripe webhook")
        .WithDescription("Recebe eventos do Stripe. Verificação de assinatura obrigatória. Não requer autenticação (Stripe envia). Segurança via Stripe-Signature.")
        .DisableAntiforgery()
        .AllowAnonymous()
        .WithTags(Tags.Tenants);
    }
}

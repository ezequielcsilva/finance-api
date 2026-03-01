using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Billing;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints.Billing;

internal sealed class CreateCheckoutSessionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("tenancy/billing/checkout/session", async (Request request, IBillingCheckoutService checkoutService, ICurrentTenant currentTenant, CancellationToken cancellationToken) =>
        {
            Guid tenantId = currentTenant.GetRequiredTenantId();

            var createRequest = new CreateCheckoutSessionRequest(
                tenantId,
                request.PlanCode,
                request.SuccessUrl,
                request.CancelUrl,
                request.CustomerEmail);

            Result<CheckoutSessionResult> result = await checkoutService.CreateSessionAsync(createRequest, cancellationToken);

            return result.Match(
                r => Results.Ok(new { CheckoutUrl = r.CheckoutUrl, SessionId = r.SessionId }),
                ApiResults.Problem);
        })
        .WithName("CreateCheckoutSession")
        .WithSummary("Create billing checkout session")
        .WithDescription("Cria sessão de checkout para upgrade de plano. O preço é resolvido no backend (anti-fraude). Retorna URL para redirecionar o usuário. Requer autenticação.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public string PlanCode { get; init; } = string.Empty;
        public string SuccessUrl { get; init; } = string.Empty;
        public string CancelUrl { get; init; } = string.Empty;
        public string? CustomerEmail { get; init; }
    }
}

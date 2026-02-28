using Finance.Common.Application.Features;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenants.Application.Webhooks.CreateWebhookSubscription;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenants.Presentation.Endpoints;

internal sealed class CreateWebhookSubscription : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("webhooks", async (
            [FromBody] Request request,
            IFeatureChecker featureChecker,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (!await featureChecker.IsAllowedAsync(FeatureNames.Webhooks, cancellationToken).ConfigureAwait(false))
            {
                return Results.Json(new
                {
                    Title = "Feature not available",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = featureChecker.GetDeniedMessage(FeatureNames.Webhooks)
                }, statusCode: StatusCodes.Status403Forbidden);
            }

            if (request.Events is null || request.Events.Length == 0)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["events"] = ["At least one event type is required."]
                });
            }

            var result = await sender.Send(
                new CreateWebhookSubscriptionCommand(request.Url, request.Secret, request.Events),
                cancellationToken).ConfigureAwait(false);

            IResult endpointResult = result.Match(
                id => Results.Created($"/api/v1/webhooks/{id}", new { Id = id }),
                ApiResults.Problem);
            return endpointResult;
        })
        .WithName("CreateWebhookSubscription")
        .WithSummary("Create webhook subscription")
        .WithDescription("Registers an endpoint to receive event notifications. Available events: transaction.created, bill.created, ledger.created, tenant.created, planned_transaction.scheduled.")
        .Produces<object>(StatusCodes.Status201Created, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .RequireAuthorization()
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public string Url { get; init; } = string.Empty;

        public string Secret { get; init; } = string.Empty;

        public string[] Events { get; init; } = [];
    }
}

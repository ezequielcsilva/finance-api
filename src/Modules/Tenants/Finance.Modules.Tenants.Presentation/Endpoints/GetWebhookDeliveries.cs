using Finance.Common.Application.Features;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenants.Application.Webhooks.GetWebhookDeliveries;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenants.Presentation.Endpoints;

internal sealed class GetWebhookDeliveries : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("webhooks/{id:guid}/deliveries", async (
            Guid id,
            [FromQuery] int limit,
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

            int effectiveLimit = limit is > 0 and <= 100 ? limit : 50;
            var result = await sender.Send(new GetWebhookDeliveriesQuery(id, effectiveLimit), cancellationToken).ConfigureAwait(false);

            return result.Match(
                deliveries => Results.Ok(deliveries),
                ApiResults.Problem);
        })
        .WithName("GetWebhookDeliveries")
        .WithSummary("List delivery history for a webhook subscription")
        .Produces<IReadOnlyList<WebhookDeliveryResponse>>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .RequireAuthorization()
        .WithTags(Tags.Tenants);
    }
}

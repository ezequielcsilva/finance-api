using Finance.Common.Application.Features;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenants.Application.Webhooks.GetWebhookSubscriptions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenants.Presentation.Endpoints;

internal sealed class GetWebhookSubscriptions : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("webhooks", async (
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

            var result = await sender.Send(new GetWebhookSubscriptionsQuery(), cancellationToken).ConfigureAwait(false);

            return result.Match(
                subscriptions => Results.Ok(subscriptions),
                ApiResults.Problem);
        })
        .WithName("GetWebhookSubscriptions")
        .WithSummary("List webhook subscriptions")
        .Produces<IReadOnlyList<WebhookSubscriptionResponse>>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .RequireAuthorization()
        .WithTags(Tags.Tenants);
    }
}

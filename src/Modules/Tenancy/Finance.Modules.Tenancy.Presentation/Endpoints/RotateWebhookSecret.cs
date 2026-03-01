using Finance.Common.Application.Features;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Webhooks.RotateWebhookSecret;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class RotateWebhookSecretEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("webhooks/{id:guid}/rotate-secret", async (
            Guid id,
            IFeatureChecker featureChecker,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (!await featureChecker.IsAllowedAsync(FeatureNames.Webhooks, cancellationToken))
            {
                return Results.Json(new
                {
                    Title = "Feature not available",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = featureChecker.GetDeniedMessage(FeatureNames.Webhooks)
                }, statusCode: StatusCodes.Status403Forbidden);
            }

            var result = await sender.Send(new RotateWebhookSecretCommand(id), cancellationToken);

            IResult endpointResult = result.Match(
                r => Results.Ok(new { NewSecret = r.NewSecret }),
                ApiResults.Problem);
            return endpointResult;
        })
        .WithName("RotateWebhookSecret")
        .WithSummary("Rotate webhook secret")
        .WithDescription("Generates a new HMAC secret for the webhook subscription. The previous secret is invalidated immediately. Update your receiver with the new secret.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization()
        .WithTags(Tags.Tenants);
    }
}

using Finance.Common.Application.Features;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Webhooks.DeleteWebhookSubscription;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class DeleteWebhookSubscription : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("webhooks/{id:guid}", async (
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

            var result = await sender.Send(new DeleteWebhookSubscriptionCommand(id), cancellationToken);
            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .WithName("DeleteWebhookSubscription")
        .WithSummary("Delete webhook subscription")
        .WithDescription("Desativa a inscrição de webhook. Requer feature Webhooks.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization()
        .WithTags(Tags.Tenants);
    }
}

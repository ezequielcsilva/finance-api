using Finance.Common.Application.Features;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.FinancialInsights.GenerateAdvice;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Advice;

internal sealed class PostAdviceGenerate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("advice/generate", async (IFeatureChecker featureChecker, ISender sender, CancellationToken cancellationToken) =>
        {
            if (!await featureChecker.IsAllowedAsync(FeatureNames.Advice, cancellationToken).ConfigureAwait(false))
            {
                return Results.Json(new
                {
                    Title = "Feature not available",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = featureChecker.GetDeniedMessage(FeatureNames.Advice)
                }, statusCode: StatusCodes.Status403Forbidden);
            }

            Result<GenerateAdviceResponse> result = await sender.Send(new GenerateAdviceCommand(), cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Accepted(string.Empty, response),
                ApiResults.Problem);
        })
        .WithName("PostAdviceGenerate")
        .WithSummary("Generate AI advice")
        .WithDescription("Triggers AI advice generation for the tenant. Returns 202 Accepted. Advice is processed in background.")
        .Produces<GenerateAdviceResponse>(StatusCodes.Status202Accepted)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}

using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.FinancialInsights.GenerateAdvice;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints;

internal sealed class PostAdviceGenerate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("advice/generate", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<GenerateAdviceResponse> result = await sender.Send(new GenerateAdviceCommand(), cancellationToken);

            return result.Match(
                response => Results.Accepted(string.Empty, response),
                ApiResults.Problem);
        })
        .WithName("PostAdviceGenerate")
        .WithSummary("Generate AI advice")
        .WithDescription("Triggers AI advice generation for the tenant. Returns 202 Accepted. Advice is processed in background.")
        .Produces<GenerateAdviceResponse>(StatusCodes.Status202Accepted)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}

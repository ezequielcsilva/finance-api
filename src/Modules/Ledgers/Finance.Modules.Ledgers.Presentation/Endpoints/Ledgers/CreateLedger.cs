using Finance.Common.Application.Features;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Ledgers;

internal sealed class CreateLedger : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("ledgers", async (Request request, ISender sender, IFeatureChecker featureChecker, CancellationToken cancellationToken) =>
        {
            if (request.Type == LedgerType.PJ && !await featureChecker.IsAllowedAsync(FeatureNames.BusinessLedger, cancellationToken).ConfigureAwait(false))
            {
                return Results.Problem(
                    title: "BusinessLedger",
                    detail: featureChecker.GetDeniedMessage(FeatureNames.BusinessLedger),
                    statusCode: StatusCodes.Status403Forbidden);
            }

            Result<Guid> result = await sender.Send(
                new CreateLedgerCommand(request.Type, request.Name),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateLedger")
        .WithSummary("Create a new ledger")
        .WithDescription("Creates a ledger (business or personal) for the current tenant.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public LedgerType Type { get; init; }

        public string Name { get; init; } = string.Empty;
    }
}

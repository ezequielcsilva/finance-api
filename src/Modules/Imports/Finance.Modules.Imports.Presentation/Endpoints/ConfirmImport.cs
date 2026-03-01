using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Imports.Application.Imports.ConfirmImport;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Imports.Presentation.Endpoints;

internal sealed class ConfirmImport : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("import/{jobId:guid}/confirm", async (
            Guid jobId,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new ConfirmImportCommand(jobId), cancellationToken);

            if (result.IsSuccess)
            {
                return Results.Ok(new { JobId = jobId });
            }

            return ApiResults.Problem(result);
        })
        .WithName("ConfirmImport")
        .WithSummary("Confirm import job")
        .WithDescription("Confirms an import job. Phase 2 stub: publishes ImportsConfirmedIntegrationEvent for testing. Cash consumer creates transactions when DestinationType=Account.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Imports);
    }
}

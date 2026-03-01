using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Imports.Application.Imports.GetImportPreview;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Imports.Presentation.Endpoints;

internal sealed class GetImportPreviewEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("import/{jobId:guid}/preview", async (Guid jobId, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<ImportPreviewResult?> result = await sender.Send(new GetImportPreviewQuery(jobId), cancellationToken);

            return result.Match(
                preview =>
                {
                    if (preview is null)
                    {
                        return Results.NotFound();
                    }

                    return Results.Ok(preview);
                },
                ApiResults.Problem);
        })
        .WithName("GetImportPreview")
        .WithSummary("Get import preview")
        .WithDescription("Returns drafts with rawLineJson and duplicatesCount.")
        .Produces<ImportPreviewResult>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Imports);
    }
}

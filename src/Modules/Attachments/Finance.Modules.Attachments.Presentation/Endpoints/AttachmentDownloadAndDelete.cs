using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Attachments.Application.Attachments.DownloadAttachment;
using Finance.Modules.Attachments.Application.Attachments.DeleteAttachment;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Attachments.Presentation.Endpoints;

internal sealed class AttachmentDownloadAndDeleteEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("attachments/{id:guid}/download", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<DownloadAttachmentResult?> result = await sender.Send(new DownloadAttachmentQuery(id), cancellationToken);

            return result.Match(
                download =>
                {
                    if (download is null)
                    {
                        return Results.NotFound();
                    }

                    return Results.File(download.Stream, download.ContentType, download.FileName);
                },
                ApiResults.Problem);
        })
        .WithName("GetAttachmentDownload")
        .WithSummary("Download attachment")
        .Produces<FileStreamResult>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Attachments);

        app.MapDelete("attachments/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new DeleteAttachmentCommand(id), cancellationToken);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("DeleteAttachment")
        .WithSummary("Delete attachment")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Attachments);
    }
}

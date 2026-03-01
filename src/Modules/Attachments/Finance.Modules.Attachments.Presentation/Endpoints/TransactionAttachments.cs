using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Attachments.Application.Attachments.CreateAttachment;
using Finance.Modules.Attachments.Application.Attachments.ListAttachments;
using Finance.Modules.Attachments.Domain;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Attachments.Presentation.Endpoints;

internal sealed class TransactionAttachmentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("cash/transactions/{id:guid}/attachments", async (Guid id, IFormFile? file, ISender sender, CancellationToken cancellationToken) =>
        {
            if (file is null || file.Length == 0)
            {
                return Results.BadRequest(new { Error = "No file uploaded" });
            }

            await using MemoryStream ms = new();
            await file.CopyToAsync(ms, cancellationToken);
            ms.Position = 0;

            Result<Guid> result = await sender.Send(
                new CreateAttachmentCommand(
                    Attachment.OwnerTypes.Transaction,
                    id,
                    file.FileName,
                    file.ContentType,
                    file.Length,
                    ms),
                cancellationToken);

            return result.Match(
                attachmentId => Results.Created($"/api/v1/attachments/{attachmentId}/download", new { Id = attachmentId }),
                ApiResults.Problem);
        })
        .WithName("PostTransactionAttachment")
        .WithSummary("Upload attachment to transaction")
        .DisableAntiforgery()
        .Produces<object>(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Attachments);

        app.MapGet("cash/transactions/{id:guid}/attachments", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<AttachmentDto>> result = await sender.Send(
                new ListAttachmentsQuery(Attachment.OwnerTypes.Transaction, id),
                cancellationToken);

            return result.Match(
                list => Results.Ok(list),
                ApiResults.Problem);
        })
        .WithName("GetTransactionAttachments")
        .WithSummary("List transaction attachments")
        .Produces<IReadOnlyList<AttachmentDto>>(StatusCodes.Status200OK)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Attachments);
    }
}

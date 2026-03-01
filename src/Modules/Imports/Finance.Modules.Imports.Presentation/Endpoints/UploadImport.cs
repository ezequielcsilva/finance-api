using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Imports.Application.Imports.UploadImport;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Imports.Presentation.Endpoints;

internal sealed class UploadImportEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("import/upload", async (HttpContext context, ISender sender, CancellationToken cancellationToken) =>
        {
            if (!context.Request.HasFormContentType)
            {
                return Results.BadRequest(new { Error = "Content-Type must be multipart/form-data" });
            }

            IFormCollection form = await context.Request.ReadFormAsync(cancellationToken);

            IFormFile? file = form.Files["file"];
            if (file is null && form.Files.Count > 0)
            {
                file = form.Files[0];
            }
            if (file is null || file.Length == 0)
            {
                return Results.BadRequest(new { Error = "File is required" });
            }

            string sourceKey = form["sourceKey"].ToString();
            if (string.IsNullOrWhiteSpace(sourceKey))
            {
                return Results.BadRequest(new { Error = "SourceKey is required" });
            }

            Guid? accountId = ParseGuid(form["accountId"].ToString());
            Guid? cardId = ParseGuid(form["cardId"].ToString());
            Guid? mappingId = ParseGuid(form["mappingId"].ToString());

            if (!accountId.HasValue && !cardId.HasValue)
            {
                return Results.BadRequest(new { Error = "AccountId or CardId is required" });
            }

            await using var ms = new MemoryStream();
            await file.CopyToAsync(ms, cancellationToken);
            ms.Position = 0;

            Result<UploadImportResult> result = await sender.Send(
                new UploadImportCommand(
                    file.FileName,
                    ms,
                    accountId,
                    cardId,
                    sourceKey,
                    mappingId),
                cancellationToken);

            return result.Match(
                r => Results.Created($"/api/v1/import/{r.JobId}/preview", r),
                ApiResults.Problem);
        })
        .WithName("UploadImport")
        .WithSummary("Upload import file")
        .WithDescription("Parses CSV, creates staging with dedup SHA-256. Requires sourceKey, file, and accountId or cardId.")
        .DisableAntiforgery()
        .Produces<UploadImportResult>(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Imports);

        static Guid? ParseGuid(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || !Guid.TryParse(value, out Guid g))
            {
                return null;
            }

            return g;
        }
    }
}

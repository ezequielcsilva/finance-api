using Finance.Common.Application.Features;
using Finance.Common.Application.Tenancy;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Ledgers.Application.Imports;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Import;

internal sealed class PostImportUpload : IEndpoint
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".ofx",
        ".csv"
    };

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("import/upload", async (
            [FromForm] Request request,
            IFeatureChecker featureChecker,
            IBackgroundImportQueue importQueue,
            ICurrentTenant currentTenant,
            CancellationToken cancellationToken) =>
        {
            if (!await featureChecker.IsAllowedAsync(FeatureNames.Import, cancellationToken).ConfigureAwait(false))
            {
                return Results.Json(new
                {
                    Title = "Feature not available",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = featureChecker.GetDeniedMessage(FeatureNames.Import)
                }, statusCode: StatusCodes.Status403Forbidden);
            }

            if (request.File is null || request.File.Length == 0)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["file"] = ["A non-empty file is required."]
                });
            }

            string extension = Path.GetExtension(request.File.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["file"] = ["Only .ofx and .csv files are supported."]
                });
            }

            if (request.AccountId == Guid.Empty)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["accountId"] = ["A valid accountId is required."]
                });
            }

            byte[] content;
            var memoryStream = new MemoryStream();
            try
            {
                await request.File.CopyToAsync(memoryStream, cancellationToken).ConfigureAwait(false);
                content = memoryStream.ToArray();
            }
            finally
            {
                await memoryStream.DisposeAsync().ConfigureAwait(false);
            }

            var importId = Guid.NewGuid();
            Guid tenantId = currentTenant.GetRequiredTenantId();
            CsvColumnMapping? columnMapping = BuildColumnMapping(request);
            Guid? defaultCategoryId = request.CategoryId != Guid.Empty ? request.CategoryId : null;

            await importQueue.EnqueueAsync(
                new ImportQueueItem(
                    tenantId,
                    request.AccountId,
                    request.File.FileName,
                    request.File.ContentType,
                    content,
                    columnMapping,
                    defaultCategoryId),
                cancellationToken).ConfigureAwait(false);

            return Results.Accepted(string.Empty, new Response(
                importId,
                request.AccountId,
                request.File.FileName,
                request.File.ContentType,
                request.File.Length,
                "Queued"));
        })
        .DisableAntiforgery()
        .Accepts<Request>("multipart/form-data")
        .WithName("PostImportUpload")
        .WithSummary("Upload import file")
        .WithDescription("Uploads an OFX or CSV file for import processing. Optional: dateColumn, amountColumn, descriptionColumn (CSV header names), categoryId (default category for all imported transactions).")
        .Produces<Response>(StatusCodes.Status202Accepted, contentType: "application/json")
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public Guid AccountId { get; init; }
        public IFormFile? File { get; init; }
        public string? DateColumn { get; init; }
        public string? AmountColumn { get; init; }
        public string? DescriptionColumn { get; init; }
        public Guid? CategoryId { get; init; }
    }

    private static CsvColumnMapping? BuildColumnMapping(Request request)
    {
        if (string.IsNullOrWhiteSpace(request.DateColumn) &&
            string.IsNullOrWhiteSpace(request.AmountColumn) &&
            string.IsNullOrWhiteSpace(request.DescriptionColumn))
        {
            return null;
        }

        return new CsvColumnMapping(
            TrimOrNull(request.DateColumn),
            TrimOrNull(request.AmountColumn),
            TrimOrNull(request.DescriptionColumn));
    }

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    internal sealed record Response(
        Guid ImportId,
        Guid AccountId,
        string FileName,
        string ContentType,
        long SizeBytes,
        string Status);
}

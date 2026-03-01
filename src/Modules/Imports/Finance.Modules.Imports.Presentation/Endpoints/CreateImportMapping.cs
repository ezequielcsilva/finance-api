using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Imports.Application.ImportMappings.CreateImportMapping;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Imports.Presentation.Endpoints;

internal sealed class CreateImportMappingEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("import/mappings", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateImportMappingCommand(
                    request.SourceKey,
                    request.DateColumn,
                    request.AmountColumn,
                    request.DescriptionColumn),
                cancellationToken);

            return result.Match(
                id => Results.Created($"/api/v1/import/mappings/{id}", new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateImportMapping")
        .WithSummary("Create import mapping")
        .WithDescription("Creates a mapping for CSV columns (date, amount, description) by source key.")
        .Produces<object>(StatusCodes.Status201Created, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Imports);
    }

    internal sealed class Request
    {
        public string SourceKey { get; init; } = string.Empty;

        public string? DateColumn { get; init; }

        public string? AmountColumn { get; init; }

        public string? DescriptionColumn { get; init; }
    }
}

using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Imports.Application.ImportMappings.GetImportMapping;
using Finance.Modules.Imports.Application.ImportMappings.GetImportMappings;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Imports.Presentation.Endpoints;

internal sealed class GetImportMappingEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("import/mappings/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<ImportMappingDto?> result = await sender.Send(new GetImportMappingQuery(id), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("GetImportMapping")
        .WithSummary("Get import mapping by id")
        .WithDescription("Retorna detalhes do mapeamento de importação (id, sourceKey, dateColumn, amountColumn, descriptionColumn, createdAtUtc).")
        .Produces<ImportMappingDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Imports);
    }
}

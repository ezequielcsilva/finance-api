using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Imports.Application.ImportMappings.GetImportMappings;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Imports.Presentation.Endpoints;

internal sealed class GetImportMappingsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("import/mappings", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<ImportMappingDto>> result = await sender.Send(new GetImportMappingsQuery(), cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetImportMappings")
        .WithSummary("List import mappings")
        .WithDescription("Returns all import mappings for the tenant.")
        .Produces<IReadOnlyList<ImportMappingDto>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Imports);
    }
}

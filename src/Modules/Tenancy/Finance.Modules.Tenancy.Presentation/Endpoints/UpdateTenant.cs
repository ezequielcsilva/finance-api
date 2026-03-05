using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Tenants.UpdateTenant;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class UpdateTenant : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("tenants/{tenantId:guid}", async (Guid tenantId, [FromBody] Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new UpdateTenantCommand(tenantId, request.Name), cancellationToken);
            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .WithName("UpdateTenant")
        .WithSummary("Update tenant (platform-admin)")
        .WithDescription("Atualiza o nome do tenant. Requer platform-admin.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.PlatformAdmin)
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;
    }
}

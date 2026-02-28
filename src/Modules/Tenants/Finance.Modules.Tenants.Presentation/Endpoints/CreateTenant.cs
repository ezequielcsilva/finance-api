using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenants.Application.Tenants.CreateTenant;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenants.Presentation.Endpoints;

internal sealed class CreateTenant : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("tenants", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(new CreateTenantCommand(request.Name), cancellationToken).ConfigureAwait(false);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateTenant")
        .WithSummary("Create new tenant")
        .WithDescription("Creates a new tenant (organization). Requires platform-admin role. Tenant context not required.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .RequireAuthorization(AuthorizationPolicies.PlatformAdmin)
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;
    }
}

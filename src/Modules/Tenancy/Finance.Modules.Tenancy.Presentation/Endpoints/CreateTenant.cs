using Finance.Common.Domain;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Tenants.CreateTenant;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class CreateTenant : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("tenants", async (Request request, ICreateTenantHandler handler, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await handler.Handle(new CreateTenantCommand(request.Name), cancellationToken);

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
        .RequireAuthorization(policy => policy.RequireRole("platform-admin"))
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags(Tags.Tenancy);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;
    }
}

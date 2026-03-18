using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Me.GetMyWorkspaces;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class GetMyWorkspaces : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("me/workspaces", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetMyWorkspacesQuery(), cancellationToken);
            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithName("GetMyWorkspaces")
        .WithSummary("List workspaces for current user")
        .WithDescription("Lista todos os workspaces (tenants) aos quais o usuário atual pertence, com role e plano.")
        .Produces<IReadOnlyList<WorkspaceDto>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization()
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags(Tags.Tenants);
    }
}

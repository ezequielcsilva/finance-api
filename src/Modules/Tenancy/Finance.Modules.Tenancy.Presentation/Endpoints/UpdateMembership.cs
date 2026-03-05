using Finance.Common.Application.Authorization;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Memberships.UpdateMembership;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class UpdateMembership : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("memberships/{membershipId:guid}", async (Guid membershipId, [FromBody] Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new UpdateMembershipCommand(membershipId, request.Role), cancellationToken);
            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .WithName("UpdateMembership")
        .WithSummary("Update membership role")
        .WithDescription("Atualiza a role do membro (tenant-admin ou tenant-user). Não permite rebaixar o último administrador.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(Permissions.MembershipsManage)
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public string Role { get; init; } = string.Empty;
    }
}

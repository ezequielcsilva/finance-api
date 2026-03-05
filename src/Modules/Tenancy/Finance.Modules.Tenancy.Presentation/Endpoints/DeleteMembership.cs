using Finance.Common.Application.Authorization;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Microsoft.AspNetCore.Mvc;
using Finance.Modules.Tenancy.Application.Memberships.DeleteMembership;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class DeleteMembership : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("memberships/{membershipId:guid}", async (Guid membershipId, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new DeleteMembershipCommand(membershipId), cancellationToken);
            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .WithName("DeleteMembership")
        .WithSummary("Remove membership")
        .WithDescription("Remove um membro do tenant. Não é possível remover o último administrador.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(Permissions.MembershipsManage)
        .WithTags(Tags.Tenants);
    }
}

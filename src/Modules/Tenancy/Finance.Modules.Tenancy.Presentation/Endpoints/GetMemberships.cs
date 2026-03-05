using Finance.Common.Application.Authorization;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Memberships.GetMemberships;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class GetMemberships : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("memberships", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetMembershipsQuery(), cancellationToken);
            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithName("GetMemberships")
        .WithSummary("List memberships")
        .WithDescription("Lista os membros do tenant atual. Requer permissão memberships:manage.")
        .Produces<IReadOnlyList<MembershipDto>>(StatusCodes.Status200OK)
        .RequireAuthorization(Permissions.MembershipsManage)
        .WithTags(Tags.Tenants);
    }
}

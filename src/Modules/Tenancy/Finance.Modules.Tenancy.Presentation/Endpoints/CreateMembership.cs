using Finance.Common.Application.Authorization;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Memberships.CreateMembership;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class CreateMembership : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("memberships", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateMembershipCommand(request.UserId, request.Email, request.Role),
                cancellationToken);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateMembership")
        .WithSummary("Create user membership in tenant")
        .WithDescription("Associates a user with the current tenant with a role (e.g. admin, member).")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .RequireAuthorization(Permissions.MembershipsManage)
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public Guid UserId { get; init; }

        public string? Email { get; init; }

        public string Role { get; init; } = string.Empty;
    }
}

using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenants.Application.UserProfiles.AnonymizeUserProfile;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenants.Presentation.Endpoints;

internal sealed class AnonymizeUserProfile : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("lgpd/users/{userId:guid}/anonymize-profile", async (Guid userId, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new AnonymizeUserProfileCommand(userId), cancellationToken).ConfigureAwait(false);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("AnonymizeUserProfile")
        .WithSummary("Anonymize user profile data (LGPD)")
        .WithDescription("Anonymizes email in user profile. Platform-admin only.")
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.PlatformAdmin)
        .WithTags(Tags.Tenants);
    }
}

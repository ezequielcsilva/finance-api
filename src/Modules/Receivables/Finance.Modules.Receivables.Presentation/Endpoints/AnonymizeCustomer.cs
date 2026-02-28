using Finance.Common.Application.Authorization;
using Finance.Common.Domain;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Receivables.Application.Customers.AnonymizeCustomer;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Receivables.Presentation.Endpoints;

internal sealed class AnonymizeCustomer : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("lgpd/customers/{customerId:guid}/anonymize", async (Guid customerId, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new AnonymizeCustomerCommand(customerId), cancellationToken).ConfigureAwait(false);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("AnonymizeCustomer")
        .WithSummary("Anonymize customer data (LGPD)")
        .WithDescription("Anonymizes personal data of a customer. Keeps the record for referential integrity. Requires lgpd:anonymize permission.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(Permissions.LgpdAnonymize)
        .WithTags(Tags.Receivables);
    }
}

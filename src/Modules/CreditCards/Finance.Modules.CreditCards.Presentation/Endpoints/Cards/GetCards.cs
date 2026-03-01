using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.CreditCards.Application.Cards.GetCards;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.CreditCards.Presentation.Endpoints.Cards;

internal sealed class GetCardsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("credit-cards", async (Guid? ledgerId, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<CardDto>> result = await sender.Send(new GetCardsQuery(ledgerId), cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("CreditCardsGetCards")
        .WithSummary("List credit cards")
        .WithDescription("Returns all cards for the tenant, optionally filtered by ledgerId.")
        .Produces<IReadOnlyList<CardDto>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.CreditCards);
    }
}

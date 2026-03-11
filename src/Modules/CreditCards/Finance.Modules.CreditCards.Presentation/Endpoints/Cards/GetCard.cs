using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.CreditCards.Application.Cards.GetCard;
using Finance.Modules.CreditCards.Application.Cards.GetCards;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.CreditCards.Presentation.Endpoints.Cards;

internal sealed class GetCardEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("credit-cards/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<CardDto?> result = await sender.Send(new GetCardQuery(id), cancellationToken);

            return result.Match(
                card => card is null ? Results.NotFound() : Results.Ok(card),
                ApiResults.Problem);
        })
        .WithName("CreditCardsGetCard")
        .WithSummary("Get credit card by ID")
        .WithDescription("Returns a single card with visual fields and bankId.")
        .Produces<CardDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithMetadata(new RequireLedgerAttribute())
        .WithTags(Tags.CreditCards);
    }
}

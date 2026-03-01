using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.CreditCards.Application.Cards.UpdateCard;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.CreditCards.Presentation.Endpoints.Cards;

internal sealed class UpdateCardEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("credit-cards/{id:guid}", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(
                new UpdateCardCommand(
                    id,
                    request.Name,
                    request.Color,
                    request.Last4,
                    request.Network,
                    request.CurrencyCode,
                    request.BankId),
                cancellationToken);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("CreditCardsUpdateCard")
        .WithSummary("Update credit card")
        .WithDescription("Partially updates a card (name, color, last4, network, currencyCode, bankId).")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.CreditCards);
    }

    internal sealed class Request
    {
        public string? Name { get; init; }
        public string? Color { get; init; }
        public string? Last4 { get; init; }
        public string? Network { get; init; }
        public string? CurrencyCode { get; init; }
        public Guid? BankId { get; init; }
    }
}

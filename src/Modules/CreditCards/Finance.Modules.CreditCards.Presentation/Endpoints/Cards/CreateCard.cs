using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.CreditCards.Application.Cards.CreateCard;
using Finance.Modules.CreditCards.Application.Cards.GetCards;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.CreditCards.Presentation.Endpoints.Cards;

internal sealed class CreateCardEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("credit-cards", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateCardCommand(
                    request.LedgerId,
                    request.Name,
                    request.ClosingDay,
                    request.DueDay,
                    request.PaymentAccountId,
                    request.CreditLimit,
                    request.Color,
                    request.Last4,
                    request.Network,
                    request.CurrencyCode ?? "BRL",
                    request.BankId),
                cancellationToken);

            return result.Match(
                id => Results.Created($"/api/v1/credit-cards/{id}", new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreditCardsCreateCard")
        .WithSummary("Create a credit card")
        .WithDescription("Creates a credit card with visual fields (color, last4, network) and optional bankId.")
        .Produces<object>(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.CreditCards);
    }

    internal sealed class Request
    {
        public Guid LedgerId { get; init; }
        public string Name { get; init; } = string.Empty;
        public int ClosingDay { get; init; }
        public int DueDay { get; init; }
        public Guid PaymentAccountId { get; init; }
        public decimal? CreditLimit { get; init; }
        public string? Color { get; init; }
        public string? Last4 { get; init; }
        public string? Network { get; init; }
        public string? CurrencyCode { get; init; }
        public Guid? BankId { get; init; }
    }
}

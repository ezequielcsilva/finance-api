using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.CreditCards.Application.Statements.GetStatements;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.CreditCards.Presentation.Endpoints.Statements;

internal sealed class GetStatementsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("credit-cards/{id:guid}/statements", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<StatementWithChargesDto>> result = await sender.Send(new GetStatementsQuery(id), cancellationToken);

            return result.Match(
                statements => Results.Ok(statements),
                ApiResults.Problem);
        })
        .WithName("CreditCardsGetStatements")
        .WithSummary("List statements with charges")
        .WithDescription("Returns all statements for the card with charges (including notes).")
        .Produces<IReadOnlyList<StatementWithChargesDto>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.CreditCards);
    }
}

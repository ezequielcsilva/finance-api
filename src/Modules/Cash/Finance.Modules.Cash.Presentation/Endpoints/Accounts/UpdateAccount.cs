using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Accounts.UpdateAccount;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Accounts;

internal sealed class UpdateAccount : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("cash/accounts/{id:guid}", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(
                new UpdateAccountCommand(
                    id,
                    request.Name,
                    request.AccountNumber,
                    request.BankId,
                    request.Agency,
                    request.Color,
                    request.Icon,
                    request.CurrencyCode),
                cancellationToken);

            return result.Match(() => Results.NoContent(), ApiResults.Problem);
        })
        .WithName("CashUpdateAccount")
        .WithSummary("Update account")
        .WithDescription("Updates account metadata (name, accountNumber, bank, agency, color, icon, currencyCode).")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }

    internal sealed class Request
    {
        public string? Name { get; init; }
        public string? AccountNumber { get; init; }
        public Guid? BankId { get; init; }
        public string? Agency { get; init; }
        public string? Color { get; init; }
        public string? Icon { get; init; }
        public string? CurrencyCode { get; init; }
    }
}

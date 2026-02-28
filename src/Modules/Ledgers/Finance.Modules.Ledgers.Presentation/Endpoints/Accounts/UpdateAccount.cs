using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Accounts.UpdateAccount;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Accounts;

internal sealed class UpdateAccount : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("accounts/{id:guid}", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(
                new UpdateAccountCommand(
                    id,
                    request.Name,
                    request.AccountNumber,
                    request.BankId,
                    request.ClearBank,
                    request.Agency,
                    request.ClosingDay,
                    request.DueDay,
                    request.PaymentAccountId,
                    request.CreditLimit),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("UpdateAccount")
        .WithSummary("Update account")
        .WithDescription("Updates account properties.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public string? Name { get; init; }
        public string? AccountNumber { get; init; }
        public Guid? BankId { get; init; }
        public bool ClearBank { get; init; }
        public string? Agency { get; init; }
        public int? ClosingDay { get; init; }
        public int? DueDay { get; init; }
        public Guid? PaymentAccountId { get; init; }
        public decimal? CreditLimit { get; init; }
    }
}

using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Accounts.GetAccount;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Accounts;

internal sealed class GetAccount : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("cash/accounts/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<AccountDetailDto?> result = await sender.Send(new GetAccountQuery(id), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("CashGetAccount")
        .WithSummary("Get account by id")
        .WithDescription("Retorna detalhes da conta (id, ledgerId, name, accountNumber, bank, agency, accountType, balance, color, icon, currencyCode, isArchived, createdAtUtc).")
        .Produces<AccountDetailDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithMetadata(new RequireLedgerAttribute())
        .WithTags(Tags.Cash);
    }
}

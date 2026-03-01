using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Ledgers.CreateLedger;
using Finance.Modules.Cash.Domain.Ledgers;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Ledgers;

internal sealed class CreateLedger : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("cash/ledgers", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateLedgerCommand(request.Type, request.Name, request.BusinessEntityId),
                cancellationToken);

            return result.Match(
                id => Results.Created($"/api/v1/cash/ledgers/{id}", new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CashCreateLedger")
        .WithSummary("Create a ledger (Cash module)")
        .WithDescription("Creates a ledger (business or personal) for the current tenant.")
        .Produces<object>(StatusCodes.Status201Created, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }

    internal sealed class Request
    {
        public LedgerType Type { get; init; }

        public string Name { get; init; } = string.Empty;

        /// <summary>Required for Business ledger; must be null for Personal.</summary>
        public Guid? BusinessEntityId { get; init; }
    }
}

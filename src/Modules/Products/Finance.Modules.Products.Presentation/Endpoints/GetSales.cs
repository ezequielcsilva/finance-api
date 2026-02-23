using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Products.Application.Sales.GetSales;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Products.Presentation.Endpoints;

internal sealed class GetSales : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("sales", async (DateTime? fromUtc, DateTime? toUtc, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<SaleResponse>> result = await sender.Send(
                new GetSalesQuery(fromUtc, toUtc),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetSales")
        .WithSummary("List sales")
        .WithDescription("Returns sales for the tenant, optionally filtered by date range (fromUtc, toUtc).")
        .Produces<IReadOnlyList<SaleResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Sales);
    }
}

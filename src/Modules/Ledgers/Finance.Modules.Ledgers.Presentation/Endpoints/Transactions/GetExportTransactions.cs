using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Export.GetExportTransactions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using System.Globalization;
using System.Text;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Transactions;

internal sealed class GetExportTransactions : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("export/transactions", async (
            DateOnly? from,
            DateOnly? to,
            Guid? accountId,
            Guid? ledgerId,
            string? format,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            DateOnly fromDate = from ?? DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-1));
            DateOnly toDate = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
            string exportFormat = (format ?? "csv").ToLowerInvariant();

            Result<IReadOnlyList<ExportTransactionDto>> result = await sender.Send(
                new GetExportTransactionsQuery(fromDate, toDate, accountId, ledgerId, exportFormat),
                cancellationToken).ConfigureAwait(false);

            if (result.IsFailure)
            {
                return ApiResults.Problem(result);
            }

            IReadOnlyList<ExportTransactionDto> items = result.Value!;
            if (exportFormat == "csv")
            {
                string csv = BuildCsv(items);
                string fileName = $"transactions_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.csv";
                return Results.File(
                    Encoding.UTF8.GetBytes(csv),
                    "text/csv; charset=utf-8",
                    fileName);
            }

            return Results.Ok(items);
        })
        .WithName("GetExportTransactions")
        .WithSummary("Export transactions")
        .WithDescription("Exports transactions in CSV format for the given date range. Optional filters: accountId, ledgerId. Max range 365 days.")
        .Produces(StatusCodes.Status200OK, contentType: "text/csv")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Export);
    }

    private static string BuildCsv(IReadOnlyList<ExportTransactionDto> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Data,Conta,Número,Valor,Descrição,Categoria,Grupo,Centro Custo,Código CC,Tags");
        foreach (ExportTransactionDto item in items)
        {
            sb.Append(EscapeCsvField(item.OccurredAtUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
            sb.Append(',');
            sb.Append(EscapeCsvField(item.AccountName));
            sb.Append(',');
            sb.Append(EscapeCsvField(item.AccountNumber ?? ""));
            sb.Append(',');
            sb.Append(item.Amount.ToString("F2", CultureInfo.InvariantCulture));
            sb.Append(',');
            sb.Append(EscapeCsvField(item.Description));
            sb.Append(',');
            sb.Append(EscapeCsvField(item.CategoryName ?? ""));
            sb.Append(',');
            sb.Append(EscapeCsvField(item.CategoryGroup ?? ""));
            sb.Append(',');
            sb.Append(EscapeCsvField(item.CostCenterName ?? ""));
            sb.Append(',');
            sb.Append(EscapeCsvField(item.CostCenterCode ?? ""));
            sb.Append(',');
            sb.Append(EscapeCsvField(item.Tags ?? ""));
            sb.AppendLine();
        }
        return sb.ToString();
    }

    private static string EscapeCsvField(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        return value;
    }
}

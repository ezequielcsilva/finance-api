using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Reminders.Application.Reminders.CreateReminder;
using Finance.Modules.Reminders.Application.Reminders.ListReminders;
using Finance.Modules.Reminders.Domain;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Reminders.Presentation.Endpoints;

internal sealed class ChargeRemindersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("credit-cards/charges/{id:guid}/reminders", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateReminderCommand(
                    Reminder.OwnerTypes.Charge,
                    id,
                    request.RemindAtUtc,
                    request.Message),
                cancellationToken);

            return result.Match(
                reminderId => Results.Created($"/api/v1/reminders/{reminderId}", new { Id = reminderId }),
                ApiResults.Problem);
        })
        .WithName("PostChargeReminder")
        .WithSummary("Create reminder for charge")
        .Produces<object>(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(RemindersTags.Reminders);

        app.MapGet("credit-cards/charges/{id:guid}/reminders", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<ReminderDto>> result = await sender.Send(
                new ListRemindersQuery(Reminder.OwnerTypes.Charge, id),
                cancellationToken);

            return result.Match(
                list => Results.Ok(list),
                ApiResults.Problem);
        })
        .WithName("GetChargeReminders")
        .WithSummary("List charge reminders")
        .Produces<IReadOnlyList<ReminderDto>>(StatusCodes.Status200OK)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(RemindersTags.Reminders);
    }

    internal sealed class Request
    {
        public DateTime RemindAtUtc { get; init; }
        public string? Message { get; init; }
    }
}

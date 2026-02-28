using System.Net;
using System.Text;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Application.Webhooks;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.Infrastructure.Database;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Finance.Modules.Tenants.Infrastructure.Webhooks;

#pragma warning disable CA1873 // Convert some logging parameters to `System.FormattableString`
[DisallowConcurrentExecution]
internal sealed class ProcessWebhookDeliveriesJob(
    IHttpClientFactory httpClientFactory,
    IWebhookDeliveryRepository deliveryRepository,
    IUnitOfWork unitOfWork,
    IWebhookSignatureService signatureService,
    ILogger<ProcessWebhookDeliveriesJob> logger) : IJob
{

    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogDebug("Webhooks - Processing pending deliveries");

        IReadOnlyList<WebhookDelivery> pending = await deliveryRepository.GetPendingAsync(20, context.CancellationToken).ConfigureAwait(false);
        if (pending.Count == 0)
        {
            return;
        }

        using HttpClient client = httpClientFactory.CreateClient();
        client.Timeout = TimeSpan.FromSeconds(30);
        client.DefaultRequestHeaders.Add("User-Agent", "Finance-API-Webhook/1.0");
        client.DefaultRequestHeaders.Add("X-Webhook-Event", string.Empty);
        client.DefaultRequestHeaders.Add("X-Webhook-Delivery-Id", string.Empty);

        foreach (WebhookDelivery delivery in pending)
        {
            if (delivery.Subscription is null)
            {
                continue;
            }

            WebhookSubscription subscription = delivery.Subscription;
            string signature = signatureService.ComputeHmacSha256Hex(delivery.PayloadJson, subscription.Secret);
            string payload = delivery.PayloadJson;

            using var request = new HttpRequestMessage(HttpMethod.Post, subscription.Url);
            request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
            request.Headers.Add("X-Webhook-Signature", $"sha256={signature}");
            request.Headers.Add("X-Webhook-Event", delivery.EventType);
            request.Headers.Add("X-Webhook-Delivery-Id", delivery.Id.ToString());

            try
            {
                HttpResponseMessage response = await client.SendAsync(request, context.CancellationToken).ConfigureAwait(false);
                string? responseBody = await response.Content.ReadAsStringAsync(context.CancellationToken).ConfigureAwait(false);
                int statusCode = (int)response.StatusCode;

                if (response.IsSuccessStatusCode)
                {
                    delivery.RecordSuccess(statusCode, Truncate(responseBody, 4096));
                    logger.LogInformation(
                        "Webhook delivery {DeliveryId} succeeded. Subscription {SubscriptionId}, Event {EventType}, Status {StatusCode}",
                        delivery.Id.ToString(), subscription.Id.ToString(), delivery.EventType, statusCode);
                }
                else
                {
                    DateTime nextRetry = ComputeNextRetry(delivery.AttemptCount + 1);
                    delivery.RecordFailure(statusCode, Truncate(responseBody, 4096),
                        $"HTTP {statusCode}: {Truncate(responseBody, 200)}", nextRetry);
                    logger.LogWarning(
                        "Webhook delivery {DeliveryId} failed. Subscription {SubscriptionId}, Event {EventType}, Status {StatusCode}. Next retry: {NextRetry}",
                        delivery.Id.ToString(), subscription.Id.ToString(), delivery.EventType, statusCode, nextRetry.ToString("O"));
                }
            }
            catch (Exception ex)
            {
                DateTime nextRetry = ComputeNextRetry(delivery.AttemptCount + 1);
                delivery.RecordFailure(null, null, ex.Message, nextRetry);
                logger.LogWarning(ex,
                    "Webhook delivery {DeliveryId} failed with exception. Subscription {SubscriptionId}. Next retry: {NextRetry}",
                    delivery.Id.ToString(), subscription.Id.ToString(), nextRetry.ToString("O"));
            }
        }

        await unitOfWork.SaveChangesAsync(context.CancellationToken).ConfigureAwait(false);
        logger.LogDebug("Webhooks - Completed processing {Count} deliveries", pending.Count);
    }

    private static DateTime ComputeNextRetry(int attemptCount)
    {
        int delayMinutes = attemptCount switch
        {
            1 => 1,
            2 => 5,
            3 => 30,
            4 => 120,
            _ => 360
        };
        return DateTime.UtcNow.AddMinutes(delayMinutes);
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}

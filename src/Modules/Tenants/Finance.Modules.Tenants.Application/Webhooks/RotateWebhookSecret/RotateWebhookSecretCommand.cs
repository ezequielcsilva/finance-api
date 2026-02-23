using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenants.Application.Webhooks.RotateWebhookSecret;

public sealed record RotateWebhookSecretCommand(Guid Id) : ICommand<RotateWebhookSecretResult>;

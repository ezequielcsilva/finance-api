using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Webhooks.RotateWebhookSecret;

public sealed record RotateWebhookSecretCommand(Guid Id) : ICommand<RotateWebhookSecretResult>;

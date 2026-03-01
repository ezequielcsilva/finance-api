# Billing — Integração Stripe (Provedor Genérico)

O módulo de billing usa **abstrações** para trocar facilmente de provedor. A implementação atual é Stripe.

---

## 1. Abstrações (troca de provedor)

| Interface | Propósito |
|-----------|-----------|
| `IBillingCheckoutService` | Cria sessão de checkout. Backend resolve preço a partir do planCode (anti-fraude). |
| `IBillingWebhookHandler` | Processa webhooks. Verificação de assinatura, idempotência, atualização de subscription. |

Para trocar para Mercado Pago ou outro provedor:
1. Criar `MercadoPagoBillingCheckoutService` : IBillingCheckoutService
2. Criar `MercadoPagoWebhookHandler` : IBillingWebhookHandler
3. Registrar no DI em `BillingServiceCollectionExtensions` (ou novo `AddMercadoPagoBilling`)
4. Adicionar endpoint `POST /tenancy/billing/webhooks/mercadopago`

**Contratos do frontend** (checkout session, subscription) permanecem iguais; só a implementação do provedor muda no backend.

---

## 2. Configuração Stripe

### appsettings / variáveis de ambiente

```json
{
  "Stripe": {
    "SecretKey": "sk_live_...",
    "WebhookSecret": "whsec_..."
  }
}
```

Variáveis de ambiente:
- `Stripe__SecretKey`
- `Stripe__WebhookSecret`

---

## 3. Fluxo seguro (checkout)

1. **Frontend** chama `POST /tenancy/billing/checkout/session` com `PlanCode`, `SuccessUrl`, `CancelUrl`, `CustomerEmail?`
2. **Backend** valida planCode, busca preço no banco (`plan.StripePriceId`), cria sessão Stripe
3. **Backend** retorna `{ CheckoutUrl, SessionId }`
4. **Frontend** redireciona usuário para `CheckoutUrl` (página Stripe; dados de cartão nunca passam pelo nosso servidor)
5. **Stripe** processa pagamento e envia webhook
6. **Backend** recebe webhook, verifica assinatura, processa idempotente, atualiza subscription

---

## 4. Webhook Stripe

### Rota

`POST /api/v1/tenancy/billing/webhooks/stripe`

Configurar no Dashboard Stripe: Webhooks → Add endpoint → URL acima.

### Eventos suportados (mínimo)

| Evento | Ação |
|--------|------|
| `checkout.session.completed` | Atualiza subscription (plan_id, stripe_customer_id, stripe_subscription_id, períodos, cancel_at_period_end) |
| `customer.subscription.updated` | Atualiza períodos e cancel_at_period_end |
| `customer.subscription.deleted` | Define subscription como Inactive |
| `invoice.paid` | No-op (aceito para evitar replays; lógica futura se necessário) |

### Segurança

- Header `Stripe-Signature` **obrigatório**. Sem ele, retorna 400.
- Assinatura verificada com `EventUtility.ConstructEvent(payload, signature, WebhookSecret)`.
- Falha na verificação → 400; não vazar segredo em logs.

### Idempotência

- Persistir `stripe_event_id` (provider_key + external_event_id) em `tenancy.billing_webhook_events`.
- Antes de processar: `TryMarkProcessedAsync(provider, eventId)`. Se já processado, retorna 200 e ignora.
- Evita reprocessamento em caso de retry do Stripe.

### Mapeamento event → subscription

- **checkout.session.completed:** metadata `tenant_id`, `plan_code`; atualiza subscription do tenant com plan_id (se plan_code válido), stripe IDs e períodos.
- **customer.subscription.updated / deleted:** lookup por `stripe_subscription_id` ou metadata `tenant_id`; atualiza status, períodos, cancel_at_period_end.

### Resposta ao Stripe

- Sucesso → 200
- Erro de validação (assinatura, payload inválido) → 400 (evitar retry infinito)
- Erro transitório (ex.: DB indisponível) → 500 (Stripe fará retry)
- **Importante:** não vazar chaves ou dados sensíveis no body da resposta.

---

## 5. Erros e observabilidade

- **Logging:** registrar falhas de assinatura com `LogWarning`; não logar payload completo (pode conter dados sensíveis).
- **Métricas:** considerar contagem de webhooks processados vs. falhos.
- **Alertas:** falhas consecutivas de assinatura ou de persistência podem indicar configuração incorreta ou ataque.

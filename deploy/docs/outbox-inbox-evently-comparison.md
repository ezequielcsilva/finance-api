# Comparação: Padrão Outbox/Inbox Finance vs Evently

## Resumo executivo

| Aspecto | Evently | Finance | Alinhado? |
|--------|---------|---------|-----------|
| **InsertOutboxMessagesInterceptor** | Sim (Common) | Sim (Common) | ✅ |
| **OutboxMessage** (Id, Type, Content, OccurredOnUtc, ProcessedOnUtc, Error) | Sim | Sim | ✅ |
| **InboxMessage** (Id, Type, Content, OccurredOnUtc, ProcessedOnUtc, Error) | Sim | Sim | ✅ |
| **ProcessOutboxJob** por módulo | Sim | Sim (Ledgers, Tenants) | ✅ |
| **ProcessInboxJob** por módulo | Sim | Sim (Ledgers, Analytics) | ✅ |
| **IntegrationEventConsumer&lt;T&gt;** genérico | Sim | Sim (Ledgers, Analytics) | ✅ |
| **Deserialização** | `TypeNameHandling.All` no JSON | Type + mapa em Ledgers e Analytics | ✅ |
| **@Content::json** (PostgreSQL jsonb) | Sim (Evently) | Sim (Ledgers, Tenants, Analytics) | ✅ |
| **outbox_message_consumers** / **inbox_message_consumers** | Sim | Sim (Ledgers, Tenants, Analytics) | ✅ |
| **IdempotentDomainEventHandler** | Sim (decorator) | Sim (Ledgers, Tenants) | ✅ |
| **IdempotentIntegrationEventHandler** | Sim (decorator) | Sim (Ledgers, Analytics) | ✅ |

---

## 1. Outbox

### 1.1 Insert no Outbox (Interceptor)

**Evently** e **Finance** seguem o mesmo padrão:
- `SaveChangesInterceptor` em `SavingChangesAsync`
- Coleta domain events de entidades, limpa, serializa para JSON
- `OutboxMessage`: Id, Type (GetType().Name), Content, OccurredOnUtc

### 1.2 Processamento (ProcessOutboxJob)

| Item | Evently | Finance (Ledgers, Tenants) |
|------|---------|---------------------------|
| Query | Id, Content | Id, Content |
| Coluna `type` | Não usa | Não usa |
| Desserialização | `DeserializeObject<IDomainEvent>` + `TypeNameHandling.All` | Igual |
| Handlers | `DomainEventHandlersFactory.GetHandlers` | Idem |
| Marcação | `processed_on_utc`, `error` | Idem |
| Idempotência por handler | Sim (`outbox_message_consumers`) | Sim |

**Evently** usa `IdempotentDomainEventHandler<T>` que:
1. Verifica se (OutboxMessageId, HandlerName) já existe em `outbox_message_consumers`
2. Se existir → retorna sem executar
3. Se não → executa handler e insere em `outbox_message_consumers`

**Finance** implementa o mesmo padrão desde 2026-02-27.

---

## 2. Inbox

### 2.1 Gravação (Consumers)

**Evently** – um `IntegrationEventConsumer<TIntegrationEvent>` por tipo:

```csharp
INSERT INTO events.inbox_messages(id, type, content, occurred_on_utc)
VALUES (@Id, @Type, @Content::json, @OccurredOnUtc)
```

- `Type` = `GetType().Name`
- `@Content::json` = coluna `jsonb` no PostgreSQL

**Finance Ledgers** – consumer genérico `IntegrationEventConsumer<T>`:

```csharp
INSERT INTO ledger.inbox_messages(id, type, content, occurred_on_utc)
VALUES (@Id, @Type, @Content, @OccurredOnUtc)
```

- `Type` = `GetType().Name`
- `@Content` = coluna `varchar/text`

**Finance Analytics** – consumers específicos:

- `TransactionCreatedAnalyticsConsumer`, `LedgerCreatedAnalyticsConsumer`, `PlannedTransactionScheduledAnalyticsConsumer`
- `Type` = `GetType().FullName` (diferente de Ledgers)
- Não usa consumer genérico

### 2.2 Processamento (ProcessInboxJob)

| Item | Evently | Finance Ledgers | Finance Analytics |
|------|---------|-----------------|-------------------|
| Query | Id, Content | Id, Type, Content | Id, Content |
| Desserialização | `DeserializeObject<IIntegrationEvent>` | Type + mapa → `DeserializeObject(content, eventType)` | `DeserializeObject<IIntegrationEvent>` |
| Idempotência por handler | Sim (`inbox_message_consumers`) | Não | Não |

**Ledgers** usa mapa de tipos explícito para desserializar por tipo concreto (mais seguro e independente de `$type` no JSON).

**Analytics** não usa a coluna `Type`; depende de `TypeNameHandling.All` no JSON.

---

## 3. Tabelas de idempotência (Evently)

Evently possui tabelas por schema de módulo:

- `{schema}.outbox_message_consumers` (outbox_message_id, name)
- `{schema}.inbox_message_consumers` (inbox_message_id, name)

PK: (message_id, handler_name). Cada handler grava uma linha após executar, evitando execução duplicada em retentativas.

Finance não possui essas tabelas nem o padrão de decorators idempotentes.

---

## 4. Recomendações

### Alta prioridade

1. **Analytics – consumer genérico**
   - Migrar para `IntegrationEventConsumer<T>` (como em Ledgers)
   - Unificar em um consumer genérico por tipo, com registro dinâmico
   - Alinhar `Type` para `GetType().Name` (não `FullName`)

2. **Analytics – ProcessInboxJob**
   - Incluir coluna `type` na query
   - Usar mapa de tipos ou descoberta de tipos para desserialização
   - Reduzir dependência de `TypeNameHandling` no JSON

### Média prioridade

3. **Idempotência por handler**
   - Criar tabelas `outbox_message_consumers` e `inbox_message_consumers` por schema
   - Implementar `IdempotentDomainEventHandler<T>` e `IdempotentIntegrationEventHandler<T>` no Common
   - Decorar os handlers nos módulos (Ledgers, Tenants, Analytics)
   - Garante que retentativas não executem o mesmo handler mais de uma vez para a mesma mensagem

### Baixa prioridade

4. **PostgreSQL `jsonb`**
   - Usar `@Content::json` / coluna `jsonb` para `content` (padrão Evently)
   - Permite queries JSON e melhor uso de índices
   - **Em fase de desenvolvimento**: os dados de `outbox_messages` e `inbox_messages` podem ser deletados para alterar o tipo da coluna

---

## 5. Estrutura de arquivos de referência (Evently)

```
Evently.Common.Infrastructure/
├── Outbox/
│   ├── OutboxMessage.cs
│   ├── OutboxMessageConsumer.cs          # entidade para idempotência
│   └── OutboxMessageConsumerConfiguration.cs
├── Inbox/
│   ├── InboxMessage.cs
│   ├── InboxMessageConsumer.cs          # entidade para idempotência
│   └── InboxMessageConsumerConfiguration.cs

Evently.Modules.{Module}.Infrastructure/
├── Outbox/
│   ├── ProcessOutboxJob.cs
│   └── IdempotentDomainEventHandler.cs  # por módulo (schema hardcoded)
├── Inbox/
│   ├── IntegrationEventConsumer.cs
│   ├── ProcessInboxJob.cs
│   └── IdempotentIntegrationEventHandler.cs
```

Os handlers Idempotent são registrados via `services.Decorate()` no módulo.

---

## 5.1 Regra DomainEvent vs IntegrationEvent (padrão Evently)

| Cenário | Usar | Pipeline |
|---------|------|----------|
| Efeito no **próprio módulo** (ex.: Ledgers gerando planned_transactions) | **DomainEventHandler** | Outbox → ProcessOutboxJob → handler executa lógica diretamente |
| Efeito **cruza módulo/schema** (ex.: Ledgers → Analytics) | **IntegrationEvent** | Outbox → handler publica IEventBus → MassTransit → Inbox → ProcessInboxJob |

**Checklist ao criar novo evento:** "Este efeito cruza módulo/schema?" Sim → IntegrationEvent. Não → DomainEventHandler interno.

**Exemplo Finance (2026-02):** InstallmentPlan Created/Updated geravam planned transactions no mesmo módulo Ledgers; foram refatorados para DomainEventHandler direto, removendo IntegrationEvent/Inbox locais.

---

## 6. Implementação concluída (2026-02-27)

- **Analytics**: Consumer genérico `IntegrationEventConsumer<T>`, `ProcessInboxJob` com coluna `type` e mapa de tipos, retrocompatibilidade para `FullName`
- **Common**: Entidades `OutboxMessageConsumer` e `InboxMessageConsumer`, configurações com schema por módulo
- **Ledgers**: `IdempotentDomainEventHandler` e `IdempotentIntegrationEventHandler`, migrations para `outbox_message_consumers` e `inbox_message_consumers`
- **Tenants**: `IdempotentDomainEventHandler`, `TenancyDesignTimeDbContextFactory`, migration para `outbox_message_consumers`
- **Analytics**: `IdempotentIntegrationEventHandler`, migration para `inbox_message_consumers`
- **MassTransit**: Configuração com `MassTransit.Newtonsoft` e `SerializerSettings.Instance` (TypeNameHandling.All, MetadataPropertyHandling.ReadAhead) para alinhamento com o pipeline Outbox/Inbox e evitar TenantId/InstallmentPlanId como Guid.Empty no inbox
- **InstallmentPlan**: PurchaseDate e FirstInstallmentDate opcionais; preenchimento automático quando omitidos (PurchaseDate = hoje; FirstInstallmentDate = para cartão calculada por ClosingDay/DueDay; para outros, igual à PurchaseDate); migration `FixInstallmentPlanInfinityDates` para corrigir dados existentes com -infinity. **Fluxo intra-módulo (padrão Evently):** `InstallmentPlanCreatedDomainEvent` e `InstallmentPlanUpdatedDomainEvent` são processados pelo DomainEventHandler no ProcessOutboxJob; geração/atualização de planned transactions ocorre diretamente (sem IntegrationEvent/Inbox). Edição via `PATCH` dispara `InstallmentPlanUpdatedDomainEvent` e regenera parcelas planejadas (remove pendentes, recria conforme plano atualizado)
- **Propagação de trace**: Outbox persiste `trace_parent`/`trace_state` (W3C); jobs restauram contexto antes de publicar; MassTransit propaga até consumer; ActivitySource `Finance.OutboxJobs`; fallback seguro para mensagens legacy

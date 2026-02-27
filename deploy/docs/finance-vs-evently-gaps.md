# Relatório de Gaps: Finance API vs Evently

## Resumo executivo

- Finance está bem alinhado com Evently em **mensageria** (outbox/inbox, idempotência, consumers genéricos, jsonb). O uso de mapa de tipos para deserialização no Finance é superior ao Evently.
- **Mensageria**: principais gaps são retry automático e dead letter queue; ambos não implementam, mas o impacto operacional é alto.
- **API/HTTP**: Finance está mais avançado em versionamento (`/api/v1`), multi-tenancy e health checks por módulo. Gaps: OpenAPI sem `SecurityRequirements` global e health sem verificação do Keycloak.
- **Arquitetura**: gap crítico na execução automática de migrations em produção no Finance; Evently roda migrations apenas em Development. Finance tem design-time factories e métricas OpenTelemetry que Evently não possui.
- **Recomendação prioritária**: revisar execução automática de migrations em produção e considerar implementar retry + dead letter para mensageria.

---

## 1. Gaps por domínio

### 1.1 Mensageria (Outbox/Inbox)

| ID | Gap | Severidade | Impacto | Prioridade |
|----|-----|------------|---------|------------|
| M1 | Retry automático para mensagens com erro | ALTA | Mensagens falhas são marcadas como processadas; não há retentativa | 1 |
| M2 | Dead letter queue | MÉDIA | Dificulta diagnóstico e recuperação de mensagens que falham repetidamente | 2 |
| M3 | Health check para mensagens com erro | BAIXA | Falta visibilidade de mensagens com `error IS NOT NULL` | 4 |
| M4 | Validação de contratos (versão/schema) | BAIXA | Dificulta evolução de contratos de evento | 5 |

**Evidências:**

- **M1** – [`src/Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure/Outbox/ProcessOutboxJob.cs`](src/Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure/Outbox/ProcessOutboxJob.cs): marca `processed_on_utc` mesmo com exceção; não há coluna `retry_count` ou `next_retry_at_utc`.
- **M2** – [`src/Common/Finance.Common.Infrastructure/Outbox/OutboxMessage.cs`](src/Common/Finance.Common.Infrastructure/Outbox/OutboxMessage.cs): não há `status` ou separação entre processado com sucesso e falha.
- **M3** – [`src/Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure/HealthChecks/LedgerInboxHealthCheck.cs`](src/Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure/HealthChecks/LedgerInboxHealthCheck.cs): verifica apenas `processed_on_utc IS NULL`; não há health para `error IS NOT NULL`.
- **M4** – [`src/Common/Finance.Common.Application/EventBus/IntegrationEvent.cs`](src/Common/Finance.Common.Application/EventBus/IntegrationEvent.cs): sem propriedade `Version`; deserialização direta sem validação de schema.

**Nota:** Evently apresenta o mesmo comportamento em M1 e M2; esses gaps são comuns aos dois projetos.

---

### 1.2 API/HTTP

| ID | Gap | Severidade | Impacto | Prioridade |
|----|-----|------------|---------|------------|
| A1 | OpenAPI sem `SecurityRequirements` global | ALTA | Documentação de segurança inconsistente | 1 |
| A2 | Health check sem Keycloak | MÉDIA | Falta de verificação de dependência externa crítica | 2 |
| A3 | Sem separação readiness/liveness | MÉDIA | Health único; readiness mais granular seria útil | 3 |
| A4 | OpenAPI sem Contact/TermsOfService/Description | BAIXA | Metadados do documento incompletos | 5 |
| A5 | Swagger UI em vez de Scalar | BAIXA | Alternativa de UI de documentação | 6 |
| A6 | Sem CustomSchemaIds para tipos Request | BAIXA | Nomes de schema menos amigáveis | 7 |

**Evidências:**

- **A1** – [`src/API/Finance.Api/Extensions/OpenApiExtensions.cs`](src/API/Finance.Api/Extensions/OpenApiExtensions.cs): sem `SecurityRequirements` global; Evently aplica em [`src/API/Evently.Api/Extensions/OpenApiExtensions.cs`](src/API/Evently.Api/Extensions/OpenApiExtensions.cs).
- **A2** – [`src/API/Finance.Api/Program.cs`](src/API/Finance.Api/Program.cs): linhas 68–75; não há `AddUrlGroup` para Keycloak; Evently usa em [`src/API/Evently.Api/Program.cs`](src/API/Evently.Api/Program.cs).
- **A3** – [`src/API/Finance.Api/Program.cs`](src/API/Finance.Api/Program.cs): 213–216; endpoint único `/health`.
- **A4–A6** – [`src/API/Finance.Api/Extensions/OpenApiExtensions.cs`](src/API/Finance.Api/Extensions/OpenApiExtensions.cs): configuração OpenAPI sem esses metadados/ajustes.

---

### 1.3 Arquitetura e operação

| ID | Gap | Severidade | Impacto | Prioridade |
|----|-----|------------|---------|------------|
| O1 | Migrations executadas em todos os ambientes | ALTA | Migrations automáticas em produção; risco em falhas ou conflitos | 1 |
| O2 | Registro de Application centralizado | MÉDIA | Possível acoplamento se forem necessárias configurações por módulo | 3 |
| O3 | OTLP exporter condicional | BAIXA | Útil para dev local; pode gerar inconsistência com Evently | 6 |

**Evidências:**

- **O1** – [`src/API/Finance.Api/Program.cs`](src/API/Finance.Api/Program.cs): 210–211, `app.ApplyMigrations()` em todos os ambientes; Evently executa apenas em Development.
- **O2** – [`src/API/Finance.Api/Program.cs`](src/API/Finance.Api/Program.cs): linha 62; `AddApplication(moduleApplicationAssemblies)` centralizado; Evently registra por módulo em cada `*Module.cs`.
- **O3** – [`src/Common/Finance.Common.Infrastructure/InfrastructureConfiguration.cs`](src/Common/Finance.Common.Infrastructure/InfrastructureConfiguration.cs): OTLP adicionado apenas se `otlpEndpoint` configurado.

---

## 2. O que já está alinhado (ou melhor que Evently)

### Mensageria
- `InsertOutboxMessagesInterceptor`, `OutboxMessage`, `InboxMessage` com mesmos campos
- `ProcessOutboxJob` e `ProcessInboxJob` por módulo
- `IntegrationEventConsumer<T>` genérico com registro dinâmico
- `IdempotentDomainEventHandler` e `IdempotentIntegrationEventHandler` com tabelas `*_message_consumers`
- Coluna `content` como `jsonb` no PostgreSQL
- **MassTransit Newtonsoft** (2026-02-27): uso de `MassTransit.Newtonsoft` com `SerializerSettings.Instance` alinhado ao Evently; evita Guid.Empty em TenantId/InstallmentPlanId no inbox
- **Finance melhor que Evently:** uso de coluna `Type` + mapa de tipos para deserialização (mais seguro)
- **Finance melhor que Evently:** commit explícito em `ProcessInboxJob`

### API/HTTP
- Padrão `IEndpoint` com descoberta por assembly
- `ApiResults.Problem(Result)` com RFC 7807
- **Finance melhor:** versionamento explícito `/api/v1`
- **Finance melhor:** multi-tenancy com validação de membership e `IScopedTenantContext`
- **Finance melhor:** RBAC com policies granulares
- **Finance melhor:** detalhes de erro condicionais por ambiente no `GlobalExceptionHandler`

### Arquitetura e operação
- Separação Application/Infrastructure/Presentation/Domain por módulo
- Scrutor para decorators de idempotência
- Quartz para jobs
- OpenTelemetry para tracing
- **Finance melhor:** `IDesignTimeDbContextFactory` para todos os DbContexts
- **Finance melhor:** métricas OpenTelemetry (Operacional, FinancialInsights)
- **Finance melhor:** health checks customizados por módulo (Ledger, Analytics)

---

## 3. Matriz de priorização

| Prioridade | ID | Gap | Domínio | Categoria | Risco |
|------------|-----|-----|---------|-----------|-------|
| 1 | O1 | Migrations em produção | Arquitetura | Operacional crítico | Crítico |
| 1 | A1 | OpenAPI SecurityRequirements | API | Governança/API | Alto |
| 1 | M1 | Retry automático | Mensageria | Operacional crítico | Alto |
| 2 | M2 | Dead letter queue | Mensageria | Operacional crítico | Médio |
| 2 | A2 | Health Keycloak | API | Governança/API | Médio |
| 3 | O2 | Application centralizado | Arquitetura | Evolução arquitetural | Médio |
| 3 | A3 | Readiness/liveness | API | Governança/API | Médio |
| 4 | M3 | Health mensagens com erro | Mensageria | Evolução arquitetural | Baixo |
| 5 | M4 | Validação de contratos | Mensageria | Evolução arquitetural | Baixo |
| 5 | A4 | OpenAPI metadados | API | Governança/API | Baixo |
| 6 | O3 | OTLP condicional | Arquitetura | Evolução arquitetural | Baixo |
| 6 | A5 | Scalar vs Swagger | API | Governança/API | Baixo |
| 7 | A6 | CustomSchemaIds | API | Governança/API | Baixo |

---

## 4. Recomendações

1. **Crítico:** Revisar execução automática de migrations em produção; considerar flag de configuração ou variável de ambiente.
2. **Alta:** Adicionar `SecurityRequirements` global no OpenAPI para documentar segurança corretamente.
3. **Alta:** Avaliar retry automático (backoff exponencial) e dead letter para mensageria, em alinhamento com Evently ou evoluções.
4. **Média:** Incluir health check do Keycloak e considerar separação readiness/liveness.
5. **Baixa:** Health check para mensagens com erro e metadados OpenAPI mais completos.

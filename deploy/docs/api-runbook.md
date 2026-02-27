# API Runbook

## Operação básica

```bash
./deploy/scripts/vm-up-apps.sh
./deploy/scripts/vm-logs.sh finance-api
./deploy/scripts/vm-logs.sh finance-worker
./deploy/scripts/vm-down-apps.sh
```

## Rollback

1. Edite `deploy/env/apps.env` e ajuste `GHCR_API_IMAGE` e `GHCR_WORKER_IMAGE` para tag anterior.
2. Rode `./deploy/scripts/vm-pull-and-restart.sh`.

## Troubleshooting rápido

- API não sobe: validar `ConnectionStrings__Database`
- erro auth: validar `Authentication__MetadataAddress` e reachability para `https://keycloak.dev.contaclara.app`
- fila/Rabbit: validar `ConnectionStrings__RabbitMQ`
- API sem porta publicada: comportamento esperado no modo com Caddy (acesso via `https://finance.dev.contaclara.app/api`)
- **API não acessível pela URL:** Ver seção [API não responde pela URL](#api-não-responde-pela-url) abaixo.
- **CORS:** Frontend em `localhost:5173` chamando API em `finance.dev.contaclara.app` → adicione em `deploy/env/apps.env`: `Cors__AllowedOrigins__1=http://localhost:5173` e rode `vm-pull-and-restart.sh` ou reinicie o container da API. Keycloak também precisa ter `http://localhost:5173` em Redirect URIs e Web Origins.
- Se precisar publicar porta em LAN: `PUBLISH_API_PORT=true ./deploy/scripts/vm-pull-and-restart.sh`
- **Jaeger sem traces:** Ver seção [Jaeger e tracing](#jaeger-e-tracing) abaixo.
- **42703: column l.ledger_type does not exist:** Causado por `type` ser palavra reservada no PostgreSQL; a query em `FinancialSnapshotReader` deve referenciar `l."type"`. Ver [Erros de banco / migrations](#erros-de-banco--migrations).
- **Compra parcelada existe no banco mas não aparece em lançamentos, dashboard nem no limite do cartão:** As parcelas só aparecem quando existem linhas em `planned_transactions`. Fluxo (padrão Evently, intra-módulo): ao criar o plano, a entidade dispara `InstallmentPlanCreatedDomainEvent` → gravado no **outbox** → o **Worker** (ProcessOutboxJob) processa o outbox e o **DomainEventHandler** gera as planned transactions diretamente (sem IntegrationEvent/Inbox). **Edição via PATCH:** ao editar um plano, a entidade dispara `InstallmentPlanUpdatedDomainEvent`; o DomainEventHandler remove parcelas pendentes e as recria conforme o plano atualizado. **O Worker precisa estar em execução** (`docker ps | grep finance-worker`; logs `docker logs finance-worker`). Se as parcelas não surgiram: (1) confira Worker; (2) para reparo imediato, chame `POST /api/v1/installment-plans/{id}/generate-planned-transactions` com o id do plano.
- **purchase_date ou first_installment_date como -infinity no banco:** A migration `FixInstallmentPlanInfinityDates` corrige registros existentes. Planos novos têm preenchimento automático quando PurchaseDate/FirstInstallmentDate não são enviados (PurchaseDate = hoje; FirstInstallmentDate calculada para cartão pelo ClosingDay/DueDay).

## API não responde pela URL

Se `https://finance.dev.contaclara.app/api` (ou a URL que você usa) parar de responder após alterações (ex.: ativar UFW), confira na **VM onde rodam os apps**:

1. **Containers da API e do Worker**
   ```bash
   docker ps -a | grep -E "finance-api|finance-worker"
   ```
   Ambos devem estar `Up`. Se estiverem `Exited`, veja os logs: `docker logs finance-api`.

2. **Firewall (UFW) na apps VM**  
   Se o UFW foi ativado (ex.: durante troubleshooting do Jaeger), ele pode estar bloqueando HTTP/HTTPS. Libere as portas do tráfego web:
   ```bash
   sudo ufw allow 80/tcp
   sudo ufw allow 443/tcp
   sudo ufw reload
   sudo ufw status
   ```
   Depois teste de novo no browser ou: `curl -sI https://finance.dev.contaclara.app/api/health` (ou a URL que você usa).

3. **Caddy / proxy reverso**  
   O acesso pela URL normalmente passa por um proxy (ex.: Caddy). Se o Caddy estiver na mesma VM, confira se o container/serviço do Caddy está de pé e se o Caddyfile aponta para o serviço `finance-api:8080` na rede `finance_stack`. Se o Caddy estiver em outra VM (infra), confira firewall e conectividade entre elas.

4. **Acesso direto na LAN (teste)**  
   Para isolar se o problema é rede/proxy ou a API em si, publique a porta da API temporariamente e teste pelo IP da VM:
   ```bash
   PUBLISH_API_PORT=true ./deploy/scripts/vm-up-apps.sh
   curl -s http://192.168.1.29:8080/health
   ```
   (troque o IP pelo da sua apps VM). Se responder, a API está ok e o problema é proxy/DNS/firewall.

## Jaeger e tracing

**Serviços que enviam traces:** a API aparece como **Finance.Api** e o Worker como **Finance.Worker**. No Jaeger UI, use o dropdown "Service" e procure por esses nomes (não por "jaeger-all-in-one", que é só o próprio Jaeger).

### Se no Jaeger só aparece o serviço "jaeger-all-in-one"

Isso indica que o Jaeger está recebendo apenas tráfego interno; a API e o Worker não estão conseguindo enviar OTLP ou o coletor OTLP está desligado.

1. **Habilitar OTLP no Jaeger (obrigatório)**  
   O container Jaeger all-in-one precisa aceitar OTLP gRPC na porta 4317. Suba o Jaeger com:
   ```bash
   COLLECTOR_OTLP_ENABLED=true
   ```
   e exponha a porta **4317** (gRPC). Sem isso, só aparecem traces do próprio Jaeger.

2. **Confirmar env nos containers**  
   Na VM onde rodam os apps:
   ```bash
   docker exec finance-api env | grep OTEL
   docker exec finance-worker env | grep OTEL
   ```
   Deve aparecer `OTEL_EXPORTER_OTLP_ENDPOINT=http://<IP_INFRA>:4317` (IP numérico, ex: `http://192.168.1.32:4317`). Se estiver vazio ou com `${INFRA_HOST}`, o Docker não expande variáveis no `env_file` — use o IP explícito em `deploy/env/apps.env`.

3. **Conectividade e firewall**  
   Da VM dos apps, a infra na porta 4317 precisa ser acessível (ex: `nc -zv 192.168.1.32 4317`). Se usar UFW na infra, libere a porta 4317 para a rede dos apps: `sudo ufw allow from 192.168.1.0/24 to any port 4317` (na **VM de infra**).

4. **"Connection refused" mesmo com UFW aberto**  
   Se na infra `nc -zv 127.0.0.1 4317` funciona mas o teste da apps-vm falha, dentro do container o Jaeger escuta em **127.0.0.1:4317** por padrão. No compose do Jaeger (repo **finance-infra**), adicione no serviço `jaeger` a variável de ambiente **`COLLECTOR_OTLP_GRPC_HOST_PORT: "0.0.0.0:4317"`**. Depois: `docker compose ... up -d --force-recreate jaeger`. Exemplo: [docker-compose.observability.jaeger-example.yml](docker-compose.observability.jaeger-example.yml).

5. **Reiniciar os apps após alterar env**  
   Depois de mudar `apps.env`, rode `./deploy/scripts/vm-pull-and-restart.sh` ou reinicie os containers da API e do Worker. Faça algumas requisições à API para gerar traces.

**Resumo (API e Worker):**

- **API:** OpenTelemetry em `AddInfrastructure`; envia para `OTEL_EXPORTER_OTLP_ENDPOINT` ou `OpenTelemetry:OtlpEndpoint`.
- **Propagação de trace em mensageria:** o outbox persiste `trace_parent`/`trace_state` (W3C) do request HTTP; jobs restauram o contexto antes de publicar; MassTransit propaga até o consumer. No Jaeger, o trace do request inclui spans `ProcessOutboxJob.*`, `ProcessOutboxMessage` e publish/consume MassTransit.
- **Worker:** `AddOpenTelemetryForWorker(builder.Configuration)`; mesmo `env_file` com `OTEL_EXPORTER_OTLP_ENDPOINT`; serviço aparece como `Finance.Worker`.
- **Frontend:** não tem OpenTelemetry; para traces do browser seria necessário instrumentar o frontend (tarefa separada).

**Checklist rápido**

- `deploy/env/apps.env`: `OTEL_EXPORTER_OTLP_ENDPOINT=http://<IP_INFRA>:4317` (IP explícito).
- Infra: Jaeger com `COLLECTOR_OTLP_ENABLED=true` e porta 4317 exposta; UFW permitindo 4317 da rede dos apps.
- Verificar: `docker exec finance-api env | grep OTEL` e `docker exec finance-worker env | grep OTEL`.
- No Jaeger UI, buscar pelos serviços **Finance.Api** e **Finance.Worker** (não "jaeger-all-in-one"). Para validar a propagação de trace em mensageria: trace de um request (ex.: POST installment-plans) deve incluir spans `ProcessOutboxJob.Ledger`, `ProcessOutboxMessage`, publish MassTransit e consume. Mensagens antigas (sem trace no outbox) geram trace novo a partir do job.

## Erros de banco / migrations

As migrations (Ledger, Tenancy, Analytics, Receivables, Products, EventLog) são aplicadas **na subida da API** em todos os ambientes (Development, IntegrationTest e Production). Ao fazer deploy, o container da API executa `ApplyMigrations()` no startup; pendências como `reserve_account_id` em `ledger.goals` são resolvidas nessa hora. Se um erro 42703 aparecer após deploy, confira os logs do container no momento do startup para ver se alguma migration falhou.

- **42703: column l.ledger_type does not exist (POSITION: 47)**  
  A coluna na tabela `ledger.ledgers` é `"type"` (palavra reservada no PostgreSQL). A query em `FinancialSnapshotReader` deve referenciar como `l."type"` (identificador entre aspas), não `l.type`. A correção está no código desse reader.

- **42703: column g.reserve_account_id does not exist**  
  A coluna é criada pela migration `AddGoalReserveAccountAndDayOfMonth`. Com migrations rodando no startup (em todos os ambientes), o próximo deploy deve aplicá-la. Se o erro persistir, rodar manualmente: `dotnet ef database update --project src/Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure --startup-project src/API/Finance.Api --context LedgerDbContext`.

- **42703: column l.ledger_type does not exist** em **GetDashboardSummaryQuery** / `/api/v1/dashboard/summary`  
  A tabela é `analytics.ledger_balance_snapshots` (módulo Analytics). A coluna `ledger_type` é adicionada pela migration `AddLedgerTypeToLedgerBalanceSnapshot` ou pela de reparo `EnsureLedgerBalanceSnapshotLedgerType`. O próximo deploy (com migrations no startup) deve aplicá-la. Se persistir: `dotnet ef database update --project src/Modules/Analytics/Finance.Modules.Analytics.Infrastructure --startup-project src/API/Finance.Api --context AnalyticsDbContext`.

## Portainer Agent

Subir:

```bash
./deploy/scripts/vm-up-portainer-agent.sh
```

Parar:

```bash
./deploy/scripts/vm-down-portainer-agent.sh
```

Validar:

```bash
docker ps | rg portainer-agent
```

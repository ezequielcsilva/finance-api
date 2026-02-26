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
- **CORS:** Frontend em `localhost:5173` chamando API em `finance.dev.contaclara.app` → adicione em `deploy/env/apps.env`: `Cors__AllowedOrigins__1=http://localhost:5173` e rode `vm-pull-and-restart.sh` ou reinicie o container da API. Keycloak também precisa ter `http://localhost:5173` em Redirect URIs e Web Origins.
- Se precisar publicar porta em LAN: `PUBLISH_API_PORT=true ./deploy/scripts/vm-pull-and-restart.sh`
- **Jaeger sem traces:** Ver seção [Jaeger e tracing](#jaeger-e-tracing) abaixo.

## Jaeger e tracing

**Por que o Jaeger não mostrava traces da API, Worker e Frontend:**

1. **API**
   - A API já usa OpenTelemetry (em `AddInfrastructure`) e envia para `OTEL_EXPORTER_OTLP_ENDPOINT` ou `OpenTelemetry:OtlpEndpoint`.
   - Se não aparecer nada no Jaeger: (1) use **IP explícito** no env (ex: `http://192.168.1.32:4317`), pois `${INFRA_HOST}` **não é expandido** pelo Docker no `env_file`; (2) confira conectividade e firewall: `docker exec finance-api env | grep OTEL` e teste acesso à infra na porta 4317.

2. **Worker**
   - O Worker **não tinha instrumentação OpenTelemetry** (apenas `AddClock` e o hosted service). Foi adicionado `AddOpenTelemetryForWorker(builder.Configuration)` e o mesmo `env_file` (`apps.env`) com `OTEL_EXPORTER_OTLP_ENDPOINT` passa a enviar traces (e métricas) para o Jaeger. Serviço aparece como `Finance.Worker`.

3. **Frontend**
   - O frontend (finance-app) **não tem** OpenTelemetry/Jaeger configurado. Para ver traces do browser seria necessário instrumentar com algo como `@opentelemetry/sdk-trace-web` e exporter OTLP (tarefa separada).

**Checklist rápido**

- `deploy/env/apps.env`: `OTEL_EXPORTER_OTLP_ENDPOINT=http://<IP_INFRA>:4317` (IP explícito).
- Infra: Jaeger com `COLLECTOR_OTLP_ENABLED=true` e porta 4317 exposta; UFW permitindo 4317 da rede dos apps.
- Verificar: `docker exec finance-api env | grep OTEL` e `docker exec finance-worker env | grep OTEL`.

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

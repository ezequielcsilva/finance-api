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
- **Worker:** `AddOpenTelemetryForWorker(builder.Configuration)`; mesmo `env_file` com `OTEL_EXPORTER_OTLP_ENDPOINT`; serviço aparece como `Finance.Worker`.
- **Frontend:** não tem OpenTelemetry; para traces do browser seria necessário instrumentar o frontend (tarefa separada).

**Checklist rápido**

- `deploy/env/apps.env`: `OTEL_EXPORTER_OTLP_ENDPOINT=http://<IP_INFRA>:4317` (IP explícito).
- Infra: Jaeger com `COLLECTOR_OTLP_ENABLED=true` e porta 4317 exposta; UFW permitindo 4317 da rede dos apps.
- Verificar: `docker exec finance-api env | grep OTEL` e `docker exec finance-worker env | grep OTEL`.
- No Jaeger UI, buscar pelos serviços **Finance.Api** e **Finance.Worker** (não "jaeger-all-in-one").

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

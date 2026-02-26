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
- **Jaeger sem traces:** O OTEL envia para `OTEL_EXPORTER_OTLP_ENDPOINT` (Jaeger OTLP gRPC na porta 4317). O valor deve ser a URL completa (ex: `http://192.168.1.32:4317`). A variável `${INFRA_HOST}` no env file **não é expandida** pelo Docker — usar o IP explícito. Verificar: `docker exec finance-api env | grep OTEL`. A API precisa conseguir alcançar a infra-vm na porta 4317 (UFW/firewall).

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

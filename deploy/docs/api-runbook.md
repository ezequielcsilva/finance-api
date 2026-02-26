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
- Se precisar publicar porta em LAN: `PUBLISH_API_PORT=true ./deploy/scripts/vm-pull-and-restart.sh`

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

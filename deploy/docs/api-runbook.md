# API Runbook

## Operação básica

```bash
./deploy/scripts/vm-up-apps.sh
./deploy/scripts/vm-logs.sh api
./deploy/scripts/vm-logs.sh worker
./deploy/scripts/vm-down-apps.sh
```

## Rollback

1. Edite `deploy/env/apps.env` e ajuste `GHCR_API_IMAGE` e `GHCR_WORKER_IMAGE` para tag anterior.
2. Rode `./deploy/scripts/vm-pull-and-restart.sh`.

## Troubleshooting rápido

- API não sobe: validar `ConnectionStrings__Default`
- erro auth: validar `Authentication__Authority` e reachability para `finance-infra-vm:8081`
- fila/Rabbit: validar `RabbitMQ__Host`, `RabbitMQ__Username`, `RabbitMQ__Password`
- API sem porta publicada: validar `API_PORT` em `deploy/env/apps.env` e `docker ps | grep finance-api` (esperado `0.0.0.0:8088->8080/tcp`)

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

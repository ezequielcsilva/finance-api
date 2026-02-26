# Deploy VM (finance-api)

## Estrutura no servidor

- Repo: `/srv/finance/finance-api`
- Env real: `/srv/finance/finance-api/deploy/env/apps.env`

## Primeira configuração

```bash
cp deploy/env/apps.env.example deploy/env/apps.env
vi deploy/env/apps.env
chmod +x deploy/scripts/*.sh
./deploy/scripts/vm-up-apps.sh
docker ps | grep finance-api
```

No padrao com Caddy, a API nao publica porta na LAN.
Entrada recomendada: `https://finance.dev.contaclara.app/api`.

Se precisar expor temporariamente:

```bash
PUBLISH_API_PORT=true ./deploy/scripts/vm-up-apps.sh
```

## Deploy contínuo (GitHub Actions)

Workflow `ci-cd.yml`:

1. `dotnet test`
2. build/push imagens API e Worker no GHCR
3. job `deploy_to_vm` com `environment: dev` (aprovação manual)
4. validação de secrets + SSH direto e `vm-pull-and-restart.sh`

## Secrets necessários

- `VM_HOST_APPS` (ex.: `finance.dev.contaclara.app` ou `192.168.1.29`)
- `VM_USER` (ex.: `deployer`)
- `SSH_PRIVATE_KEY`

## Portainer Agent (opcional, recomendado)

Para gerenciar containers da `apps-vm` no Portainer da `infra-vm`, suba o agent:

```bash
chmod +x deploy/scripts/*.sh
./deploy/scripts/vm-up-portainer-agent.sh
```

No Portainer da infra:

1. `Environments` -> `Add environment`
2. `Docker Standalone` + `Agent`
3. URL: `192.168.1.29:9001` (ou hostname da apps-vm)

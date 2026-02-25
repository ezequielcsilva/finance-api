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

Portas recomendadas na `apps-vm`:

- API externa: `8088` (`API_PORT=8088`)
- frontend externa: `8080` (quando subir o `finance-app`)

## Deploy contínuo (GitHub Actions)

Workflow `ci-cd.yml`:

1. `dotnet test`
2. build/push imagens API e Worker no GHCR
3. job `deploy_to_vm` com `environment: homelab` (aprovação manual)
4. conexão Tailscale + SSH e `vm-pull-and-restart.sh`

## Secrets necessários

- `TAILSCALE_AUTHKEY`
- `VM_HOST_APPS` (ex.: `finance-apps-vm`)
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
3. URL: `finance-apps-vm.tail572d0b.ts.net:9001` (ou IP Tailscale da apps-vm)

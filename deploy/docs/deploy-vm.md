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
```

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

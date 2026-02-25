# Local Debug apontando para infra-vm

## Opção 1: script direto

```bash
INFRA_HOST=finance-infra-vm ./deploy/scripts/local-run-against-infra-vm.sh
```

## Opção 2: arquivo local

Crie `.env.local-infra` (nao commitar) com suas variáveis e exporte:

```bash
./deploy/scripts/local-export-env-from-file.sh .env.local-infra
dotnet run --project src/API/Finance.Api/Finance.Api.csproj
```

## Checklist Keycloak

- `Authentication__Authority` aponta para `http://finance-infra-vm:8081/realms/finance`
- client da API configurado no realm importado
- para testes de frontend local, manter redirect URIs/origins de `http://localhost:3000/*`

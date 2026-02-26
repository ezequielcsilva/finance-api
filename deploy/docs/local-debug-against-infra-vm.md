# Local Debug contra infra-vm

## Modo rapido (script)

```bash
INFRA_HOST=192.168.1.32 ./deploy/scripts/local-run-against-infra-vm.sh
```

## Modo arquivo local

Crie `.env.local-infra` (nao commitar), exporte e rode a API:

```bash
./deploy/scripts/local-export-env-from-file.sh .env.local-infra
dotnet run --project src/API/Finance.Api/Finance.Api.csproj
```

## Keycloak (cliente do frontend)

No cliente do Keycloak usado pelo frontend, configure:

- Redirect URIs: `https://finance.dev.contaclara.app/*`, `http://localhost:5173/*` (se frontend local)
- Web Origins: `https://finance.dev.contaclara.app`, `http://localhost:5173` (se frontend local)

## Checklist CORS do backend

- Permitir origin `https://finance.dev.contaclara.app`
- **Frontend local contra API remota:** adicione `Cors__AllowedOrigins__1=http://localhost:5173` (e `__2` para 3000 se React) no `apps.env` da VM/deploy. Sem isso, requisições de `localhost:5173` para `finance.dev.contaclara.app` falham por CORS.
- Se usar cookies/auth stateful, habilitar credenciais no CORS
- Confirmar `Authentication__MetadataAddress` e `Keycloak__Authority` com `https://keycloak.dev.contaclara.app`

# Finance API

Sistema de controle financeiro PJ → PF → Gastos. Modular Monolith multi-tenant, pronto para SaaS.

## Stack

- .NET 10, EF Core, PostgreSQL, Keycloak (OIDC/JWT), Redis, MassTransit, Quartz, Serilog, OpenTelemetry

## Estrutura

- **Host:** `src/API/Finance.Api`
- **Módulos:** Tenancy, Cash, Taxonomy, Pockets, CreditCards, Imports, Attachments, Reminders, Reporting
- **Comunicação:** Integration Events via Outbox/Inbox (padrão Evently)

Ver [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) para arquitetura e operação. Ver [docs/FRONTEND.md](docs/FRONTEND.md) para integração com o frontend.

## Como subir

### Docker Compose

```bash
docker compose up -d
```

Sobe: Postgres 5432, Keycloak 18080, API 5000/5001, Seq 5341, Jaeger 16686.

### Aspire AppHost

```bash
cd src/Hosts/Finance.AppHost
dotnet run
```

### Verificação

```bash
curl http://localhost:5000/health
open http://localhost:5000/scalar
```

## Keycloak

- **Admin:** http://localhost:18080 (admin/admin)
- **Usuário dev:** admin/admin123 (platform-admin)
- **Registro:** `POST /auth/register` cria tenant-admin; `POST /me/bootstrap` retorna tenantId, plan, featureFlags
- **Header:** `X-Tenant-Id` obrigatório em requisições

### Obter token (dev)

```bash
curl -X POST "http://localhost:18080/realms/finance/protocol/openid-connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "client_id=finance-api" -d "client_secret=finance-api-secret" \
  -d "grant_type=password" -d "username=admin" -d "password=admin123"
```

## Deploy

Variáveis principais: `Keycloak__Authority`, `Keycloak__AdminUsername`/`AdminPassword`, `ConnectionStrings__Database`, `Authentication__MetadataAddress`. Ver [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) seção Deploy e operação.

## Migrations

Aplicadas no startup. Para criar:

```bash
# Cash
dotnet ef migrations add Nome --project src/Modules/Cash/Finance.Modules.Cash.Infrastructure \
  --startup-project src/API/Finance.Api --context CashDbContext

# Tenancy
dotnet ef migrations add Nome --project src/Modules/Tenancy/Finance.Modules.Tenancy.Infrastructure \
  --startup-project src/API/Finance.Api --context TenancyDbContext
```

## Licença

Este projeto está licenciado sob a [Licença MIT](LICENSE).

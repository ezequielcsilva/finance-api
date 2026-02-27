# Referência de Arquitetura — Evently

Documento de contexto para **replicar** este projeto ou usá-lo como referência em outro. Use este arquivo no Cursor (por exemplo em `.cursor/rules` ou como contexto) para manter consistência de arquitetura, tecnologias e padrões.

---

## Para o Cursor (contexto rápido)

- **Projeto:** .NET 10 modular monolith, CQRS (MediatR), Vertical Slice por módulo.
- **Ao replicar ou criar código:** siga a estrutura de módulos (Domain → Application → Infrastructure + Presentation + IntegrationEvents). API referencia só *Infrastructure* de cada módulo. Novos endpoints = classe `IEndpoint` no Presentation; novos casos de uso = Command/Query + Handler + opcional Validator no Application.
- **Comunicação entre módulos:** apenas Integration Events (projeto *IntegrationEvents*). Nada de referenciar Domain/Application de outro módulo.
- **Nomenclatura:** `Evently.Modules.{Nome}.{Layer}`, `Add{Nome}Module`, `ConfigureConsumers` por módulo, `modules.{nome}.json` para config.
- **Testes:** Unit (por módulo), Integration (WebApplicationFactory + BaseIntegrationTest), Architecture (NetArchTest para camadas e isolamento de módulos).

---

## 1. Visão geral

- **Stack:** .NET 10, C#, ASP.NET Core (Minimal APIs / Endpoints), PostgreSQL, Redis, Keycloak, MassTransit (in-memory), Quartz, Serilog, OpenTelemetry.
- **Arquitetura:** Modular Monolith com **Vertical Slice** por módulo. Cada módulo é um Bounded Context com camadas bem definidas.
- **Padrões:** CQRS (MediatR), Domain Events, Integration Events, Outbox/Inbox, Result pattern, Repository, Unit of Work.

---

## 2. Estrutura da solution

```
Evently.sln
├── src/
│   ├── API/
│   │   └── Evently.Api                 # Host único, referencia apenas *Infrastructure dos módulos
│   ├── Common/
│   │   ├── Evently.Common.Application   # MediatR, FluentValidation, Result, ICommand/IQuery, EventBus
│   │   ├── Evently.Common.Domain       # Entity, IDomainEvent, DomainEvent, Result, Error
│   │   ├── Evently.Common.Infrastructure # Auth, Cache, Outbox interceptor, MassTransit, Quartz, OpenTelemetry
│   │   └── Evently.Common.Presentation  # IEndpoint, AddEndpoints/MapEndpoints, Results (ApiResults)
│   └── Modules/
│       ├── Events/     # Bounded Context: eventos, categorias, ticket types
│       ├── Users/      # Bounded Context: usuários, permissões, perfil
│       ├── Ticketing/ # Bounded Context: carrinho, pedidos, pagamentos, ingressos
│       └── Attendance/ # Bounded Context: check-in, participantes
├── test/
│   ├── Evently.ArchitectureTests   # Regras entre módulos e camadas (NetArchTest)
│   └── Evently.IntegrationTests    # Testes E2E contra a API
└── docker-compose.yml              # API, Postgres, Redis, Keycloak, Seq, Jaeger
```

**Regra:** A API **não** referencia Domain/Application/Presentation diretamente; referencia apenas o projeto **Infrastructure** de cada módulo. O Infrastructure é o "composition root" do módulo.

---

## 3. Estrutura de um módulo (template)

Cada módulo segue o mesmo esquema. Nome do módulo: `{Nome}` (ex: Ticketing).

| Projeto | Responsabilidade | Dependências (dentro do módulo) |
|--------|--------------------|----------------------------------|
| **Evently.Modules.{Nome}.Domain** | Entidades, value objects, domain events. Zero dependências de outros projetos. | Common.Domain |
| **Evently.Modules.{Nome}.Application** | Commands, Queries, Handlers (MediatR), validators, interfaces de repositórios e serviços. | Domain, Common.Application |
| **Evently.Modules.{Nome}.Infrastructure** | DbContext, repositórios, jobs (Outbox/Inbox), registro do módulo (`Add{Nome}Module`). | Application, Common.Infrastructure, Common.Presentation, IntegrationEvents (próprio e de outros) |
| **Evently.Modules.{Nome}.Presentation** | Endpoints (IEndpoint), DTOs de request/response, integration event handlers. | Application, Common.Presentation |
| **Evently.Modules.{Nome}.IntegrationEvents** | Contratos de integração (eventos publicados/consumidos). Apenas DTOs. | Common.Application (IIntegrationEvent / EventBus) |
| **Evently.Modules.{Nome}.UnitTests** | Testes de domínio e de handlers. | Domain, Application, xUnit, NSubstitute/FluentAssertions |
| **Evently.Modules.{Nome}.IntegrationTests** | Testes contra a API (WebApplicationFactory). | API (ou TestHost), Application |
| **Evently.Modules.{Nome}.ArchitectureTests** | Regras de camadas e de isolamento entre módulos (NetArchTest). | Todos os projetos do módulo |

**AssemblyReference:** Cada projeto de aplicação/apresentação tem uma classe estática `AssemblyReference` com `public static readonly Assembly Assembly => typeof(AssemblyReference).Assembly;` para descoberta de handlers e endpoints.

---

## 4. Camadas e dependências (regras rígidas)

- **Domain:** não depende de Application nem Infrastructure.
- **Application:** não depende de Infrastructure nem Presentation.
- **Presentation:** não depende de Infrastructure.
- **Infrastructure:** pode depender de Application, Domain, Presentation (para registrar endpoints e handlers) e **IntegrationEvents** (próprio e de outros módulos).

Comunicação entre módulos: apenas via **Integration Events** (contratos em projetos `*.IntegrationEvents`). Nenhum módulo referencia Domain/Application de outro módulo.

---

## 5. API (Program.cs) — ordem de configuração

1. Serilog (ReadFrom.Configuration).
2. ExceptionHandler + ProblemDetails.
3. AddEndpointsApiExplorer + Swagger.
4. **AddApplication(assembly[])** — assemblies **Application** de cada módulo.
5. Connection strings (Database, Cache) — GetConnectionStringOrThrow.
6. **AddInfrastructure(…)** — Auth, EventBus, Outbox interceptor, Quartz, Redis/Cache, MassTransit, OpenTelemetry. Inclui **ConfigureConsumers** de cada módulo.
7. HealthChecks (NpgSql, Redis, KeyCloak).
8. **AddModuleConfiguration([ "users", "events", "ticketing", "attendance" ])** — carrega `modules.{module}.json` e `modules.{module}.Development.json`.
9. **Add{Nome}Module(Configuration)** para cada módulo (Events, Users, Ticketing, Attendance).
10. Build.
11. Em Development: UseSwagger, ApplyMigrations (todos os DbContexts).
12. MapHealthChecks, UseLogContextTraceLogging, UseSerilogRequestLogging, UseExceptionHandler, UseAuthentication, UseAuthorization, **MapEndpoints()**, Run.

**Migrations:** Cada módulo tem seu próprio DbContext e schema (ex: `Schemas.Ticketing`). MigrationExtensions aplica migração para cada contexto (UsersDbContext, EventsDbContext, TicketingDbContext, AttendanceDbContext).

---

## 6. Módulo — método de extensão Add{Nome}Module

Padrão (exemplo Ticketing):

```csharp
public static IServiceCollection AddTicketingModule(this IServiceCollection services, IConfiguration configuration)
{
    services.AddDomainEventHandlers();   // Application assembly, IDomainEventHandler, decorado com IdempotentDomainEventHandler<>
    services.AddIntegrationEventHandlers(); // Presentation assembly, IIntegrationEventHandler, decorado com IdempotentIntegrationEventHandler<>
    services.AddInfrastructure(configuration); // DbContext, repositórios, UnitOfWork, jobs Outbox/Inbox, opções
    services.AddEndpoints(Presentation.AssemblyReference.Assembly);
    return services;
}
```

Além disso, cada módulo expõe **ConfigureConsumers(IRegistrationConfigurator)** para registrar MassTransit consumers de Integration Events (IntegrationEventConsumer<T>).

---

## 7. Application — CQRS e MediatR

- **ICommand** / **ICommand<TResponse>** → **ICommandHandler<TCommand>** / **ICommandHandler<TCommand, TResponse>** (retornam **Result** / **Result<T>**).
- **IQuery<TResponse>** → **IQueryHandler<TQuery, TResponse>** (retorna **Result<TResponse>**).
- Handlers são registrados por assembly (AddApplication(moduleApplicationAssemblies)).
- Pipelines: ExceptionHandling, RequestLogging, Validation (FluentValidation).
- **Result:** Success/Failure com **Error**. Nada de exceções para falhas de negócio.

---

## 8. Domain

- **Entity:** base com lista de **IDomainEvent**, **Raise(domainEvent)**, **ClearDomainEvents()**.
- **IDomainEvent:** Id, OccurredOnUtc.
- **DomainEvent:** classe base abstrata com Id e OccurredOnUtc.
- **IInitiatorDomainEvent:** interface para eventos auditáveis; propriedade `InitiatorUserId` (Guid?) identifica o usuário que iniciou a operação.
- Entidades/agregados disparam eventos com **Raise(new MeuDomainEvent(...))**; o dispatching é feito na infra (Outbox + ProcessOutboxJob).
- **Regra:** Command handlers **não** publicam integration events. Apenas agregados/entidades levantam domain events; `IDomainEventHandler<>` (executado pelo ProcessOutboxJob) é o **único** ponto que publica integration events via IEventBus.
- **Regra DomainEvent vs IntegrationEvent (padrão Evently):** Use `IntegrationEvent` **apenas** quando o efeito precisa atravessar módulo/schema/banco diferente. Se a alteração é do próprio módulo (ex.: Ledgers gerando planned transactions a partir de InstallmentPlan no mesmo schema), execute a lógica **diretamente no DomainEventHandler** — não publique IntegrationEvent nem use Inbox. **Checklist para novos eventos:** "Este efeito cruza módulo/schema?" Sim → IntegrationEvent + IEventBus + Inbox. Não → DomainEventHandler interno.

---

## 9. Outbox e Inbox

- **Outbox:** Domain events levantados por entidades são persistidos na mesma transação do DbContext (InsertOutboxMessagesInterceptor). Job Quartz (ProcessOutboxJob ou ProcessTenancyOutboxJob) lê mensagens, despacha para IDomainEventHandler, marca como processadas. **IDomainEventHandler é o único ponto que publica integration events** (IEventBus.PublishAsync) quando o efeito cruza módulo; para efeitos intra-módulo, o handler executa a lógica diretamente sem publicar IntegrationEvent.
- **Inbox:** Integration events chegam via MassTransit; são persistidos (por consumer) e processados por job (ProcessInboxJob) com **IIntegrationEventHandler**, decorados com **IdempotentIntegrationEventHandler**. Usado apenas para eventos **cross-module**.
- **DomainEvent vs IntegrationEvent:** Use IntegrationEvent somente quando o efeito precisa atravessar módulo/schema. Efeitos intra-módulo (ex.: Ledgers gerando planned transactions a partir de InstallmentPlan) ficam no DomainEventHandler.
- Configuração por módulo em `modules.{module}.json`: ex. `"Ticketing": { "Outbox": { "IntervalInSeconds", "BatchSize" }, "Inbox": { ... } }`.

---

## 10. Presentation — Endpoints

- **IEndpoint:** interface com **void MapEndpoint(IEndpointRouteBuilder app)**.
- Endpoints são classes que implementam IEndpoint e são descobertas por assembly (AddEndpoints(assembly)). Em MapEndpoints(), cada IEndpoint é resolvido e MapEndpoint é chamado.
- Padrão: endpoint recebe Request (DTO), **ISender** (MediatR), serviços opcionais (ex: ICustomerContext); chama **sender.Send(command/query)**; retorna **result.Match(() => Results.Ok(), ApiResults.Problem)**.
- Autorização: **RequireAuthorization(Permissions.X)**. Tags para Swagger: **WithTags(Tags.Carts)** (exemplo).

---

## 11. Integration Events

- **IIntegrationEvent** (Common.Application.EventBus): Id, OccurredOnUtc.
- **IntegrationEvent:** classe base abstrata.
- Cada módulo tem projeto **IntegrationEvents** com eventos que o módulo **publica** (para outros consumirem). Outros módulos registram **IntegrationEventConsumer<TIntegrationEvent>** no ConfigureConsumers e, no Inbox, implementam **IIntegrationEventHandler<TIntegrationEvent>** no **Presentation** do módulo consumidor.

---

## 12. Infraestrutura compartilhada (Common.Infrastructure)

- Autenticação (JWT, Keycloak), autorização (policy + permissions).
- **IEventBus** (publicar integration events via MassTransit).
- **InsertOutboxMessagesInterceptor** (EF Core).
- **IDbConnectionFactory** (Dapper), **IDateTimeProvider**, **ICacheService** (Redis ou memory).
- Quartz (jobs de Outbox/Inbox).
- MassTransit: **MassTransit.Newtonsoft** com `SerializerSettings.Instance` (TypeNameHandling.All) para alinhamento com Evently e evitar Guid.Empty no inbox. UsingRabbitMq quando configurado; UsingInMemory quando RabbitMQ ausente. Kebab-case endpoint names. Consumers registrados por cada módulo.
- OpenTelemetry: ASP.NET Core, HttpClient, EF Core, Redis, Npgsql, MassTransit.

---

## 13. Configuração

- **appsettings.json** + **appsettings.Development.json** na API (ConnectionStrings, Authentication, KeyCloak, Serilog, OTEL).
- **modules.{module}.json** e **modules.{module}.Development.json** por módulo (ex: Outbox/Inbox, opções específicas). Carregados via **AddModuleConfiguration(modules)** no Program.

---

## 14. Testes

- **Unit:** por módulo, em *UnitTests; testam entidades e handlers (MediatR) em memória.
- **Integration:** *IntegrationTests; **IntegrationTestWebAppFactory** (WebApplicationFactory), **BaseIntegrationTest** com **ISender** e escopo; collection para compartilhar a factory.
- **Architecture:** Evently.ArchitectureTests (módulos não dependem de outros; exclusão de IntegrationEvents). Por módulo: LayerTests (Domain → Application → Infrastructure → Presentation sem quebras de camada). NetArchTest + FluentAssertions.

---

## 15. Docker

- **evently.api:** build da API, portas 5000/5001.
- **evently.database:** Postgres 17.
- **evently.identity:** Keycloak (import-realm).
- **evently.seq:** Seq (logs).
- **evently.redis:** Redis.
- **evently.jaeger:** Jaeger (tracing).

---

## 16. Build e qualidade

- **Directory.Build.props:** TargetFramework net8.0, ImplicitUsings, Nullable, AnalysisLevel latest, TreatWarningsAsErrors, EnforceCodeStyleInBuild, SonarAnalyzer.
- **.editorconfig:** convenções C# (file-scoped namespaces, indent 4, naming, etc.).

---

## 17. Checklist ao criar um novo módulo

1. Criar pastas: Domain, Application, Infrastructure, Presentation, IntegrationEvents, UnitTests, IntegrationTests, ArchitectureTests.
2. Domain: entidades, domain events, sem referência a Application/Infrastructure.
3. Application: commands/queries, handlers, validators, interfaces (repositórios, etc.).
4. IntegrationEvents: DTOs de eventos publicados (herdam IntegrationEvent).
5. Infrastructure: DbContext (schema próprio), repositórios, Add{Nome}Module, AddDomainEventHandlers, AddIntegrationEventHandlers, AddEndpoints(Presentation), ConfigureConsumers(IntegrationEventConsumer<T> para eventos consumidos), Outbox/Inbox options e jobs.
6. Presentation: classes IEndpoint, IIntegrationEventHandler para eventos de outros módulos.
7. Registrar na API: AddModuleConfiguration, Add{Nome}Module, assembly Application em AddApplication, ConfigureConsumers em AddInfrastructure, ApplyMigrations para o novo DbContext.
8. Adicionar modules.{nome}.json (e .Development se necessário).
9. ArchitectureTests: LayerTests + teste de "módulo não depende de outros" (excluindo IntegrationEvents).

Use este documento como **fonte única de verdade** para decisões de arquitetura ao replicar ou estender o projeto no Cursor.

---

## 18. Diferenças do Finance hoje (vs. Evently)

Este projeto Finance segue a referência Evently com algumas adaptações:

- **Stack:** .NET 10 (não .NET 8); Serilog, Seq, OpenTelemetry configurados (docker-compose e AppHost Aspire).
- **Módulos:** Tenants, Ledgers, Analytics, Receivables, Products (estrutura `Finance.Modules.{Nome}.{Layer}`).
- **Layering:** `ICurrentTenant` e `ICurrentUser` em `Finance.Common.Application`; implementações em Infrastructure.
- **Query Filter:** `HasQueryFilter` em entidades `ITenantEntity` (LedgersDbContext, TenancyDbContext, AnalyticsDbContext, ReceivablesDbContext, ProductsDbContext).
- **RBAC granular:** `Permissions` em Common.Application; `IPermissionChecker`, `PermissionAuthorizationHandler`; políticas para `memberships:manage`, `periods:close`, `periods:reopen`, `lgpd:anonymize`. tenant-user excluído de membros e fechamento de período.
- **LGPD:** Job `LgpdRetentionJob` purga `event_log` antigo; `LgpdDataAccessAuditMiddleware` registra `lgpd.data_access`; endpoints de anonimização para Customer e UserProfile.
- **Webhooks:** `WebhookSubscription`, `WebhookDelivery`; eventos transaction.created, bill.created, etc.; assinatura HMAC-SHA256; rotação de segredo.
- **Boundaries:** Analytics isolado; read-model em schema `analytics` alimentado por Integration Events do Ledger.
- **Integration Events:** Publicados somente por `IDomainEventHandler<>` (após processamento do outbox). Tenants: `TenantCreatedIntegrationEvent` via `TenantCreatedDomainEventHandler`. Ledgers: `TransactionCreatedIntegrationEvent`, `BillCreatedIntegrationEvent`, `LedgerCreatedIntegrationEvent`, `PlannedTransactionScheduledIntegrationEvent` via seus DomainEventHandlers. Consumidos por `IIntegrationEventHandler<>` e MassTransit consumers (Inbox).
- **Migrations:** Tenants, Ledgers, Analytics, Receivables, Products e Common com migrations versionadas; `ApplyMigrations()` em Development/IntegrationTest.
- **Testes:** `tests/Finance.ArchitectureTests` (NetArchTest), `tests/Finance.IntegrationTests` (WebApplicationFactory + Testcontainers).
- **AppHost:** .NET Aspire 13 com Aspire.AppHost.Sdk em `src/Hosts/Finance.AppHost` (Postgres, PgAdmin, Seq, API).

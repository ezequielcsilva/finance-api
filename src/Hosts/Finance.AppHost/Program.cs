IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<PostgresDatabaseResource> postgres = builder.AddPostgres("finance-db")
    .WithPgAdmin()
    .AddDatabase("Database", "finance");

// Seq (logs estruturados)
IResourceBuilder<SeqResource> seq = builder.AddSeq("seq")
    .WithDataVolume("seq-data");

// Redis (cache distribuído) - ConnectionStrings:Cache
IResourceBuilder<RedisResource> redis = builder.AddRedis("Cache")
    .WithDataVolume("redis-data");

// RabbitMQ (MassTransit) - ConnectionStrings:RabbitMQ
// Usa credenciais explícitas: o usuário "guest" padrão só aceita conexões de localhost no RabbitMQ.
// Com usuário/senha customizados, conexões de outros containers passam a funcionar.
IResourceBuilder<ParameterResource> rabbitMqUser = builder.AddParameter("rabbitmq-username", "finance");
IResourceBuilder<ParameterResource> rabbitMqPass = builder.AddParameter("rabbitmq-password", "finance", secret: true);
IResourceBuilder<RabbitMQServerResource> rabbitMq = builder.AddRabbitMQ("RabbitMQ", rabbitMqUser, rabbitMqPass)
    .WithEnvironment("RABBITMQ_DEFAULT_USER", "finance")
    .WithEnvironment("RABBITMQ_DEFAULT_PASS", "finance")
    .WithManagementPlugin()
    .WithDataVolume("rabbitmq-data");

// Keycloak (identity) - porta 18080 como no docker-compose; realm importado de .files
builder.AddContainer("keycloak", "quay.io/keycloak/keycloak", "26.5.1")
    .WithHttpEndpoint(port: 18080, targetPort: 8080, name: "http")
    .WithArgs("start-dev", "--import-realm")
    .WithEnvironment("KEYCLOAK_ADMIN", "admin")
    .WithEnvironment("KEYCLOAK_ADMIN_PASSWORD", "admin")
    .WithEnvironment("KC_HEALTH_ENABLED", "true")
    .WithBindMount("../../../.files", "/opt/keycloak/data/import", isReadOnly: true);

// Jaeger (tracing OTLP)
IResourceBuilder<ContainerResource> jaeger = builder.AddContainer("jaeger", "jaegertracing/all-in-one", "latest")
    .WithHttpEndpoint(port: 16686, targetPort: 16686, name: "ui")
    .WithEndpoint(port: 4317, targetPort: 4317, name: "otlp-grpc")
    .WithEndpoint(port: 4318, targetPort: 4318, name: "otlp-http")
    .WithEnvironment("COLLECTOR_OTLP_ENABLED", "true");

// API - referências injetam connection strings; Keycloak/Jaeger via env vars
builder.AddProject("finance-api", "../../API/Finance.Api/Finance.Api.csproj")
    .WithReference(postgres)
    .WithReference(seq)
    .WithReference(redis)
    .WithReference(rabbitMq)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("Serilog__WriteTo__1__Args__ServerUrl", seq.GetEndpoint("http"))
    .WithEnvironment("Authentication__MetadataAddress", "http://localhost:18080/realms/finance/.well-known/openid-configuration")
    .WithEnvironment("Authentication__TokenValidationParameters__ValidIssuers__0", "http://localhost:18080/realms/finance")
    .WithEnvironment("Authentication__Audience", "finance-api")
    .WithEnvironment("OpenTelemetry__OtlpEndpoint", jaeger.GetEndpoint("otlp-grpc"));

await builder.Build().RunAsync();

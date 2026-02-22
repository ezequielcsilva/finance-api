IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

// Postgres - database "Database" para que WithReference injete ConnectionStrings__Database
IResourceBuilder<PostgresDatabaseResource> postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .AddDatabase("Database", "finance");

// Seq (logs estruturados)
IResourceBuilder<SeqResource> seq = builder.AddSeq("seq")
    .WithDataVolume("seq-data");

// API (usa path pois AppHost pode ser buildado isoladamente)
builder.AddProject("finance-api", "../../API/Finance.Api/Finance.Api.csproj")
    .WithReference(postgres)
    .WithReference(seq)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("Serilog__WriteTo__1__Args__ServerUrl", seq.GetEndpoint("http"));

builder.Build().Run();

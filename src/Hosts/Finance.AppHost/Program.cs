IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

// Postgres - AddDatabase("Database") faz Aspire injetar ConnectionStrings__Database
IResourceBuilder<PostgresDatabaseResource> postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .AddDatabase("Database", "finance");

// Seq (logs estruturados)
IResourceBuilder<SeqResource> seq = builder.AddSeq("seq")
    .WithDataVolume("seq-data");

// API - WithReference injeta connection string e URL do Seq automaticamente
builder.AddProject("finance-api", "../../API/Finance.Api/Finance.Api.csproj")
    .WithReference(postgres)
    .WithReference(seq)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("Serilog__WriteTo__1__Args__ServerUrl", seq.GetEndpoint("http"));

await builder.Build().RunAsync();

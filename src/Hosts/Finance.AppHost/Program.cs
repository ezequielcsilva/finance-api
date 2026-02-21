var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .AddDatabase("finance");

_ = builder.AddProject<Projects.Finance_Api>("finance.api")
    .WithReference(postgres)
    .WithEnvironment("ConnectionStrings__Database", postgres.GetConnectionString("finance"));

builder.Build().Run();

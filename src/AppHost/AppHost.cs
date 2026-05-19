var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var appdb = postgres.AddDatabase("appdb");

var migrations = builder.AddProject<Projects.Migrations>("migrations")
    .WithReference(appdb)
    .WaitFor(appdb);

builder.AddProject<Projects.WebApi>("webapi")
    .WithReference(appdb)
    .WaitFor(appdb)
    .WaitForCompletion(migrations);

builder.Build().Run();

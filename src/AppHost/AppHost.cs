var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var appdb = postgres.AddDatabase("appdb");

var migrations = builder.AddProject<Projects.Migrations>("migrations")
    .WithReference(appdb)
    .WaitFor(appdb);

builder.AddContainer("webapi", "webapi")
    .WithDockerfile("..", "WebApi/Dockerfile")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithReference(appdb)
    .WaitFor(appdb)
    .WaitForCompletion(migrations)
    .WithHttpEndpoint(targetPort: 8080, name: "http")
    .WithUrlForEndpoint(
        "http",
        _ => new ResourceUrlAnnotation
        {
            Url = "/scalar",
            DisplayText = "Scalar",
            DisplayLocation = UrlDisplayLocation.SummaryAndDetails
        });

builder.Build().Run();

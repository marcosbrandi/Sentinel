var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImageTag("17.5")
    .WithDataVolume();

var sentinelDatabase = postgres.AddDatabase("sentinel-db");

var api = builder.AddDockerfile(
        "sentinel-api",
        contextPath: "../..",
        dockerfilePath: "src/Sentinel.Api/Dockerfile")
    .WithHttpEndpoint(targetPort: 8080, name: "http")
    .WithHttpHealthCheck("/health/live")
    // Dev-only scaffold: Development is forced here so the local scaffold
    // runs without Auth-Gateway. Never promote this to HML/PRD.
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithReference(sentinelDatabase, "DefaultConnection")
    .WaitFor(sentinelDatabase);

builder.AddDockerfile(
        "sentinel-web",
        contextPath: "../..",
        dockerfilePath: "src/Sentinel.Web/Dockerfile")
    .WithHttpEndpoint(targetPort: 8080, name: "http")
    .WithHttpHealthCheck("/health/live")
    .WaitFor(api);

builder.Build().Run();

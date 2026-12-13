using Sentinel.Application;
using Sentinel.Infrastructure;
using Sentinel.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddHostedService<ScanWorker>();

await builder.Build().RunAsync();

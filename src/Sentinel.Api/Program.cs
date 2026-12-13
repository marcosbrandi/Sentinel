using Sentinel.Application;
using Sentinel.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Fail closed outside Development until Auth-Gateway login is wired:
// the foundation scaffold exposes no write endpoints at all.
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var app = builder.Build();

app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));

app.Run();

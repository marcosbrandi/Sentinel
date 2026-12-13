using Sentinel.Application;
using Sentinel.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Fail closed outside Development until Auth-Gateway login is wired:
// without an issuer configured, the scaffold refuses to start rather
// than serve anything beyond a local development run.
if (!builder.Environment.IsDevelopment()
    && string.IsNullOrWhiteSpace(builder.Configuration["AuthGateway:Issuer"]))
{
    throw new InvalidOperationException(
        "AuthGateway:Issuer is not configured. Refusing to start outside Development until Auth-Gateway login is wired.");
}
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));

app.Run();

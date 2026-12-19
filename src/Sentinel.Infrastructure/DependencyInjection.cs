using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sentinel.Infrastructure.Persistence;

namespace Sentinel.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers EF Core/PostgreSQL persistence when a DefaultConnection
    /// connection string is configured (Aspire provides it in DEV).
    /// Authentication wiring stays in the deferred final phase.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration? configuration = null)
    {
        var connectionString = configuration?.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            services.AddDbContext<SentinelDbContext>(options =>
                options.UseNpgsql(connectionString));
        }
        return services;
    }
}

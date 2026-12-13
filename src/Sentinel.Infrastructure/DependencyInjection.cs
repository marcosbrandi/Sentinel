using Microsoft.Extensions.DependencyInjection;

namespace Sentinel.Infrastructure;

public static class DependencyInjection
{
    // EF Core + PostgreSQL registration lands with the persistence slice.
    // No schema or production migration exists in the foundation scaffold.
    public static IServiceCollection AddInfrastructure(this IServiceCollection services) => services;
}

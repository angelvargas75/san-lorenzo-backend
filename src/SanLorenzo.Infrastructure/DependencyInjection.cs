using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SanLorenzo.Infrastructure.Persistence;

namespace SanLorenzo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        return services;
    }
}
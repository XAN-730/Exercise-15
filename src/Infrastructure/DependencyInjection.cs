using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Infrastructure.Data;
using System;

namespace UTMMRKT.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Database connection string 'DefaultConnection' is not configured.");
        }

        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory(connectionString));

        services.AddScoped<IProductRepository, Repositories.ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, Repositories.SaleRepositoryImpl>();

        return services;
    }
}

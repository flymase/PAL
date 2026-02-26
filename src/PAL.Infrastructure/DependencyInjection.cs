using FluentMigrator.Runner;
using PAL.Application.Abstractions;
using PAL.Infrastructure.Persistence.Dapper;
using PAL.Infrastructure.Persistence.InMemory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PAL.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var useDatabase = configuration.GetValue<bool>("Features:UseDatabase");

        if (!useDatabase)
        {
            services.AddSingleton<IUserRepository, InMemoryUserRepository>();
            services.AddScoped<IDashboardReadRepository, InMemoryDashboardReadRepository>();
            return services;
        }

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing connection string: DefaultConnection");

        services.AddSingleton<ISqlConnectionFactory>(_ => new SqlConnectionFactory(connectionString));
        services.AddScoped<IDashboardReadRepository, DashboardReadRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services
            .AddFluentMigratorCore()
            .ConfigureRunner(runner =>
                runner
                    .AddSqlServer()
                    .WithGlobalConnectionString(connectionString)
                    .ScanIn(typeof(DependencyInjection).Assembly).For.Migrations())
            .AddLogging(logging => logging.AddFluentMigratorConsole());

        return services;
    }
}

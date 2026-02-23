using PAL.Application.Features.Dashboard;
using Microsoft.Extensions.DependencyInjection;

namespace PAL.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}

using PAL.Application.Features.Dashboard;
using PAL.Application.Features.Users;
using Microsoft.Extensions.DependencyInjection;

namespace PAL.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}

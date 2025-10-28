using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Core.Repositories;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Infrastructure;

public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services
            .AddData()
            .AddRepositories();

        return services;
    }

    private static IServiceCollection AddData(this IServiceCollection services)
    {
        services.AddDbContext<TaskManagementDbContext>(options =>
            options.UseInMemoryDatabase("TaskManagementDb"));

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ITaskItemRepository, TaskItemRepository>();

        return services;
    }
}

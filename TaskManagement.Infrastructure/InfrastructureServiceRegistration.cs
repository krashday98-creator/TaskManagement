using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Interfaces;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, bool useInMemory = false)
    {
        if (useInMemory)
        {
            services.AddDbContext<TaskDbContext>(options =>
                options.UseInMemoryDatabase("TaskDb"));
        }
        else
        {
            // Для реальной базы
            services.AddDbContext<TaskDbContext>(options =>
                options.UseSqlServer("Connection_String"));
        }

        services.AddScoped<ITaskRepository, TaskRepository>();
        return services;
    }
}
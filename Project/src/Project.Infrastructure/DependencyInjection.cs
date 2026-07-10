using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Project.Application.Abstraction.Persistance;
using Project.Infrastructure.Persistance;
using Project.Infrastructure.Persistance.Repository;

namespace Project.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if(string.IsNullOrEmpty(connectionString))
            throw new Exception("Connection string not found");

        services.AddDbContext<ProjectDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IProjectRepository, ProjectRepository>();

        return services;
    }
}
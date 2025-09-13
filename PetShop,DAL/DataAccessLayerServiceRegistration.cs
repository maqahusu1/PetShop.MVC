using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetShop_DAL.DataContext;
using Microsoft.Extensions.Configuration;


namespace PetShop_DAL;

public static class DataAccessLayerServiceRegistration
{
    public static IServiceCollection AddDataAccessLayerServices(this IServiceCollection services, IConfiguration configuration)
    {
        
        services.AddDbContext<AppDbContext>(options =>
             options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"), options =>
             {
                  options.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
             }));

        services.AddScoped<DataInitializer>();

        return services;
    }
}

using Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyPortal.Configuration
{
    public static class DbContextConfiguration
    {
        public static IServiceCollection AddDbServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("dbConnection"), 
                
                    b => b.MigrationsAssembly("Data"));
            }, ServiceLifetime.Scoped);
    
            return services;
        }
    }
}

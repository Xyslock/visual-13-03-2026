using CleanArchitecture.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Presentation
{
    public static class ConfigurationServices
    {
        public static void AddConfigurationServices(this IServiceCollection services, IConfiguration configuration)
        {
            var useSqlite = configuration["DatabaseProvider"] == "SQLite";
            var connectionString = configuration.GetConnectionString("DefaultConnection")!;

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                if (useSqlite)
                    options.UseSqlite(connectionString);
                else
                    options.UseSqlServer(connectionString);
            });
        }
    }
}

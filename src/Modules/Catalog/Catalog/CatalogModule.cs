using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Catalog.Data.Seed;


namespace Catalog
{
    //A static for our extension method to register the Catalog module services in the DI container.
    public static class CatalogModule
    {
        public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
        {
            //Register the Catalog module services here. Add services to the container 
            //API Endpoint Services 

            //Application Use case services 

            //Data - Infrastructure services 
            var connectionString = configuration.GetConnectionString("Database");

            services.AddDbContext<CatalogDbContext>(options => 
               options.UseNpgsql(connectionString)
            );

            services.AddScoped<IDataSeeder, CatalogDataSeeder>();
            return services;
        }

        public static IApplicationBuilder UseCatalogModule(this IApplicationBuilder app)
        {
            //Configure the Http request pipeline app
            //UseAPIService/
            //UseApplicationService 
            //UseInfrastructureService

            app.UseMigration<CatalogDbContext>();
            //InitialiseDatabaseAsync(app).GetAwaiter().GetResult();

            return app;
        }

    }
}

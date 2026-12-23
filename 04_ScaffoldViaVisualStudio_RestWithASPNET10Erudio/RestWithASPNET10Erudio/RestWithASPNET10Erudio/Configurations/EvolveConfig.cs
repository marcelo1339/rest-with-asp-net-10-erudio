using Serilog;
using EvolveDb;
using Microsoft.Data.SqlClient;

namespace RestWithASPNET10Erudio.Configurations;

public static class EvolveConfig
{
    public static IServiceCollection AddEvolveConfiguration(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment
    )
    {
        if (environment.IsDevelopment())
        {
            var connectionString = configuration["MSSQLServerSQLConnection:ConnectionString"];

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentNullException("Connection string 'MSSQLServerSQLConnectionString' not found.");
            }

            var password = configuration["DB_PASSWORD"];

            if (string.IsNullOrEmpty(password))
            {
                throw new InvalidOperationException("Database password not found or empty");
            }

            var connectionStrBuilder = new SqlConnectionStringBuilder(connectionString)
            {
                Password=password
            };

            try
            {
                using var evolveConnection = new SqlConnection(connectionStrBuilder.ToString());

                var evolve = new Evolve(
                    evolveConnection,
                    Log.Information
                )
                {
                    // migrations guarda as migrações propriamente ditas e dataset as seeds que alimentam o banco
                  Locations= new List<string> { "db/migrations", "db/dataset" },
                  IsEraseDisabled = true
                };

                evolve.Migrate();
            } 
            catch ( Exception ex)
            {
                Log.Error(ex, "An error ocurred while migrating the database.");
                throw;
            }

        }

        return services;
    }
}

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestWithASPNET10Erudio.Models.Context;

namespace RestWithASPNET10Erudio.Configurations;

public static class DatabaseConfig
{
    public static IServiceCollection AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["MSSQLServerSQLConnection:ConnectionString"];
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentNullException("Connection string not found or empty");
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

        services.AddDbContext<MSSQLContext>(options =>
        {
            options.UseSqlServer(connectionStrBuilder.ConnectionString);
        });

        return services;

    }
}

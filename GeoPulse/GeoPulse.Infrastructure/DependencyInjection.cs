using GeoPulse.Application.Common.Interfaces;
using GeoPulse.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GeoPulse.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        // Render injects Postgres connection info as a DATABASE_URL env var,
        // but in URI form (postgres://user:pass@host:port/db) — Npgsql needs
        // the "Host=...;Username=..." key-value format instead, so we convert.
        // Locally, we fall back to the "Postgres" connection string in appsettings.json,
        // which is already in the correct format.
        var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
        var connectionString = !string.IsNullOrEmpty(databaseUrl)
            ? ConvertPostgresUrlToNpgsqlConnectionString(databaseUrl)
            : configuration.GetConnectionString("Postgres");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        return services;
    }

    // Converts postgres://user:pass@host:port/dbname into the
    // Host=...;Port=...;Database=...;Username=...;Password=... format
    // that Npgsql actually expects.
    private static string ConvertPostgresUrlToNpgsqlConnectionString(string databaseUrl)
    {
        var uri = new Uri(databaseUrl);
        var userInfo = uri.UserInfo.Split(':', 2);
        var username = Uri.UnescapeDataString(userInfo[0]);
        var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "";
        var port = uri.Port > 0 ? uri.Port : 5432;
        var database = uri.AbsolutePath.TrimStart('/');

        return $"Host={uri.Host};Port={port};Database={database};" +
               $"Username={username};Password={password};" +
               "SSL Mode=Require;Trust Server Certificate=true";
    }
}
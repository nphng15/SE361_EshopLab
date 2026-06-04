using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Data.Seed;

namespace Shared.Data;
public static class Extentions
{
    public static IApplicationBuilder UseMigration<TContext>(this IApplicationBuilder app)
        where TContext : DbContext
    {
        MigrateDatabaseAsync<TContext>(app.ApplicationServices).GetAwaiter().GetResult();

        SeedDataAsync(app.ApplicationServices).GetAwaiter().GetResult();

        return app;
    }    

    private static async Task MigrateDatabaseAsync<TContext>(IServiceProvider serviceProvider)
        where TContext : DbContext
    {
        const int maxRetryCount = 10;

        for (var retry = 1; retry <= maxRetryCount; retry++)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();

                var context = scope.ServiceProvider.GetRequiredService<TContext>();
                await context.Database.MigrateAsync();
                return;
            }
            catch (Exception exception) when (retry < maxRetryCount)
            {
                using var scope = serviceProvider.CreateScope();
                var logger = scope.ServiceProvider.GetService<ILogger<TContext>>();

                logger?.LogWarning(
                    exception,
                    "Migration for {DbContext} failed. Retrying {Retry}/{MaxRetryCount}...",
                    typeof(TContext).Name,
                    retry,
                    maxRetryCount);

                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }

    private static async Task SeedDataAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var seeders = scope.ServiceProvider.GetServices<IDataSeeder>();
        foreach (var seeder in seeders)
        {
            await seeder.SeedAllAsync();
        }
    }
}

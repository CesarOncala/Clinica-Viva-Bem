using Microsoft.EntityFrameworkCore;

namespace ClinicaVivaBem.Data;

public static class DatabaseMigrationExtensions
{
    /// <summary>
    /// Applies pending EF Core migrations, retrying while the database is still starting
    /// (useful with docker compose, where MySQL may accept connections a bit after the app starts).
    /// </summary>
    public static async Task MigrateDatabaseAsync(this WebApplication app, int maxAttempts = 10)
    {
        var logger = app.Logger;

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var scope = app.Services.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<DataBaseContext>();
                await db.Database.MigrateAsync();
                logger.LogInformation("Database migrations applied.");
                return;
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                logger.LogWarning(ex, "Could not apply migrations (attempt {Attempt}/{Max}). Retrying in 3s...", attempt, maxAttempts);
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }
}

namespace Authentication.Api.Extensions
{
    using Microsoft.EntityFrameworkCore;
    using DataContext;

    /// <summary>
    /// Provides extension methods for applying database migrations at startup.
    /// </summary>
    public static class MigrationExtension
    {
        /// <summary>
        /// Applies pending database migrations. No-op when using the in-memory provider.
        /// </summary>
        /// <param name="app">The application builder.</param>
        public static void ApplyMigrations(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<ContextDB>();

            var databaseProvider = dbContext.Database.ProviderName;

            if (databaseProvider != null && databaseProvider.Contains("InMemory"))
            {
                // No apply migrations for in-memory provider
                return;
            }

            dbContext.Database.Migrate();
        }
    }
}

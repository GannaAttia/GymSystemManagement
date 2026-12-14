using GymSystemManagement.Context;
using GymSystemManagement.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymSystemManagement
{
    public static class ProgramExtension
    { 
        public static async Task <WebApplication> MigrateAndSeed (this WebApplication app)
        {
           

            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            // Check Bindding Migrations and Apply Migrations if any 
            if ((await dbContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();
            }
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            var ct = new CancellationToken();
            await GymDataSeeding.SeedAsync(dbContext, folderPath, ct);
            return app;
        }
    }
}

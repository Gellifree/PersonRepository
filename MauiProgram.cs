using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using PersonRepository.Data;
using PersonRepository.Services;
using System.IO;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace PersonRepository
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Configure SQLite EF Core
            // Allow overriding the database location via appsettings.json placed next to the app executable.
            // appsettings.json example: { "DatabasePath": "personrepo.db" }
            string? dbPath = null;
            try
            {
                var configFile = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(configFile))
                {
                    var json = File.ReadAllText(configFile);
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("DatabasePath", out var el))
                    {
                        var configured = el.GetString();
                        if (!string.IsNullOrWhiteSpace(configured))
                        {
                            // If a relative path is provided, resolve it relative to the app base directory.
                            dbPath = Path.IsPathRooted(configured)
                                ? configured
                                : Path.Combine(AppContext.BaseDirectory, configured);
                        }
                    }
                }
            }
            catch
            {
                // ignore config errors and fall back to default
            }

            if (string.IsNullOrWhiteSpace(dbPath))
            {
                dbPath = Path.Combine(FileSystem.AppDataDirectory, "personrepo.db");
            }

            // Emit the resolved DB path so you can verify which file will be used at runtime.
            System.Diagnostics.Debug.WriteLine($"Resolved DB path: {dbPath}");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            builder.Services.AddScoped<IPersonService, PersonService>();

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // Ensure database schema matches the model.
            // During DEBUG we delete and recreate the DB so schema changes are applied automatically.
            try
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                // Ensure database is created (do not delete existing DB so data is preserved)
                db.Database.EnsureCreated();
                // Add the Team column for databases created by older versions of the app.
                db.Database.ExecuteSqlRaw("ALTER TABLE People ADD COLUMN Team TEXT NOT NULL DEFAULT ''");
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex) when (ex.SqliteErrorCode == 1 && ex.Message.Contains("duplicate column name", StringComparison.OrdinalIgnoreCase))
            {
                // The Team column already exists.
            }

            return app;
        }
    }
}

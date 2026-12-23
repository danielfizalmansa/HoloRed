using System.Text.Json.Serialization;
using HoloRed.Application.Interfaces;
using HoloRed.Infrastructure.Migrations;
using HoloRed.Infrastructure.Seeders;
using HoloRed.Infrastructure.Services;
using HoloRed.Middleware;

namespace HoloRed
{
    public class Program
    {
        public static async Task<int> Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services
                .AddControllers()
                .AddJsonOptions(opts =>
                {
                    opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });

            builder.Services.AddOpenApi();

            // Redis gestiona radar y atraques (dos interfaces, un solo servicio)
            builder.Services.AddSingleton<RedisService>();
            builder.Services.AddSingleton<IRadarService>(sp => sp.GetRequiredService<RedisService>());
            builder.Services.AddSingleton<IFlotaService>(sp => sp.GetRequiredService<RedisService>());

            builder.Services.AddSingleton<ITelemetriaService, CassandraService>();
            builder.Services.AddSingleton<IInteligenciaService, Neo4jService>();

            // Migrators + seeders
            builder.Services.AddSingleton<CassandraMigrator>();
            builder.Services.AddSingleton<Neo4jMigrator>();
            builder.Services.AddSingleton<CassandraSeeder>();
            builder.Services.AddSingleton<Neo4jSeeder>();
            builder.Services.AddSingleton<RedisSeeder>();

            var app = builder.Build();

            // Modos CLI: "migrate" y "seed" ejecutan y salen.
            if (args.Contains("migrate") || args.Contains("seed"))
            {
                await RunMigrations(app.Services);
                if (args.Contains("seed"))
                    await RunSeeders(app.Services);
                return 0;
            }

            // Auto-migrate en arranque (desactivable con Database:AutoMigrate=false)
            var autoMigrate = app.Configuration.GetValue("Database:AutoMigrate", true);
            if (autoMigrate)
                await RunMigrations(app.Services);

            if (app.Environment.IsDevelopment())
                app.MapOpenApi();

            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseHttpsRedirection();
            app.UseMiddleware<ApiKeyMiddleware>();
            app.MapControllers();
            await app.RunAsync();
            return 0;
        }

        private static async Task RunMigrations(IServiceProvider services)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Ejecutando migraciones...");
            await services.GetRequiredService<CassandraMigrator>().MigrateAsync();
            await services.GetRequiredService<Neo4jMigrator>().MigrateAsync();
            logger.LogInformation("Migraciones completadas.");
        }

        private static async Task RunSeeders(IServiceProvider services)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Ejecutando seeders...");
            await services.GetRequiredService<CassandraSeeder>().SeedAsync();
            await services.GetRequiredService<Neo4jSeeder>().SeedAsync();
            await services.GetRequiredService<RedisSeeder>().SeedAsync();
            logger.LogInformation("Seeders completados.");
        }
    }
}

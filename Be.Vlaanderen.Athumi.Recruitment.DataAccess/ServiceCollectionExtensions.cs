using Be.Vlaanderen.Athumi.Recruitment.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Be.Vlaanderen.Athumi.Recruitment.DataAccess;

public static class ServiceCollectionExtensions
{
    public const string ConnectionStringName = "Recruitment";

    internal const string LocalConnectionString =
        "Host=localhost;Port=5432;Database=recruitment;Username=junior;Password=junior";

    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<RecruitmentContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IRecruitmentUnitOfWork, RecruitmentUnitOfWork>();
        return services;
    }

    /// <summary>
    /// Runs the EF Core migrations and optionally seeds sample data.
    /// </summary>
    public static async Task MigrateDatabase(this IServiceProvider services, bool seed)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<RecruitmentContext>();

        if (!context.Database.GetMigrations().Any())
        {
            throw new InvalidOperationException(
                "No EF Core migrations found. Run scripts/create-migrations.ps1 (or .sh) first, see the README.");
        }

        await context.Database.MigrateAsync();

        if (seed)
        {
            var timeProvider = scope.ServiceProvider.GetService<TimeProvider>() ?? TimeProvider.System;
            await OrderSeeder.SeedAsync(context, timeProvider, CancellationToken.None);
        }
    }
}

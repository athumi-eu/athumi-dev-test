using Be.Vlaanderen.Athumi.Recruitment.DataAccess;

namespace Be.Vlaanderen.Athumi.Recruitment.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();

        // The Api creates the database and seeds it with sample data.
        await host.Services.MigrateDatabase(seed: true);

        await host.RunAsync();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder => webBuilder.UseStartup<Startup>());
}

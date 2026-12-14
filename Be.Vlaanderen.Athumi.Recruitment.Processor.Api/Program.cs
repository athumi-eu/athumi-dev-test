using Be.Vlaanderen.Athumi.Recruitment.DataAccess;

namespace Be.Vlaanderen.Athumi.Recruitment.Processor.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();

        // Both hosts run the migrations; only the Api seeds sample data.
        await host.Services.MigrateDatabase(seed: false);

        await host.RunAsync();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder => webBuilder.UseStartup<Startup>());
}

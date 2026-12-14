using Be.Vlaanderen.Athumi.Recruitment.Application;
using Be.Vlaanderen.Athumi.Recruitment.DataAccess;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Options;

namespace Be.Vlaanderen.Athumi.Recruitment.Processor.Api;

public class Startup(IConfiguration configuration)
{
    public void ConfigureServices(IServiceCollection services)
    {
        var serviceBusOptions = configuration.GetSection(ServiceBusOptions.ServiceBus).Get<ServiceBusOptions>()
            ?? throw new InvalidOperationException($"Configuration section '{ServiceBusOptions.ServiceBus}' is missing.");
        var connectionString = configuration.GetConnectionString(DataAccess.ServiceCollectionExtensions.ConnectionStringName)
            ?? throw new InvalidOperationException("Connection string 'Recruitment' is missing.");

        services.AddHealthChecks().AddDbContextCheck<RecruitmentContext>();

        services.AddApplication();
        services.AddDataAccess(connectionString);
        services.AddServiceBus(serviceBusOptions);

        services.AddMediator((Mediator.MediatorOptions options) => options.ServiceLifetime = ServiceLifetime.Scoped);
    }

    public void Configure(IApplicationBuilder app)
    {
        app.UseRouting();
        app.UseEndpoints(endpoints => endpoints.MapHealthChecks("/health"));
    }
}

using Be.Vlaanderen.Athumi.Recruitment.Application;
using Be.Vlaanderen.Athumi.Recruitment.DataAccess;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Options;

namespace Be.Vlaanderen.Athumi.Recruitment.Api;

public class Startup(IConfiguration configuration)
{
    public void ConfigureServices(IServiceCollection services)
    {
        var serviceBusOptions = configuration.GetSection(ServiceBusOptions.ServiceBus).Get<ServiceBusOptions>()
            ?? throw new InvalidOperationException($"Configuration section '{ServiceBusOptions.ServiceBus}' is missing.");
        var connectionString = configuration.GetConnectionString(DataAccess.ServiceCollectionExtensions.ConnectionStringName)
            ?? throw new InvalidOperationException("Connection string 'Recruitment' is missing.");

        services.AddControllers();
        services.AddRouting(options => options.LowercaseUrls = true);
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            var xmlFile = Path.Combine(AppContext.BaseDirectory, "Be.Vlaanderen.Athumi.Recruitment.DTO.xml");
            if (File.Exists(xmlFile))
            {
                options.IncludeXmlComments(xmlFile);
            }
        });

        services.AddHealthChecks().AddDbContextCheck<RecruitmentContext>();

        services.AddApplication();
        services.AddDataAccess(connectionString);
        services.AddServiceBus(serviceBusOptions);

        services.AddMediator((Mediator.MediatorOptions options) => options.ServiceLifetime = ServiceLifetime.Scoped);
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseRouting();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapHealthChecks("/health");
        });
    }
}

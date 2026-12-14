using Be.Vlaanderen.Athumi.Recruitment.DTO.Options;
using MassTransit;

namespace Be.Vlaanderen.Athumi.Recruitment.Api;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// The Api only publishes messages; the consumers live in the Processor.Api.
    /// </summary>
    public static IServiceCollection AddServiceBus(this IServiceCollection services, ServiceBusOptions serviceBusOptions)
    {
        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(serviceBusOptions.Host, serviceBusOptions.VirtualHost, host =>
                {
                    host.Username(serviceBusOptions.UserName);
                    host.Password(serviceBusOptions.Password);
                });
            });
        });

        return services;
    }
}

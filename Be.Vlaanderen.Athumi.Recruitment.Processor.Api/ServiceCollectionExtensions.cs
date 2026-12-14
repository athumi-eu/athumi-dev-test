using Be.Vlaanderen.Athumi.Recruitment.DTO;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Options;
using MassTransit;

namespace Be.Vlaanderen.Athumi.Recruitment.Processor.Api;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServiceBus(this IServiceCollection services, ServiceBusOptions serviceBusOptions)
    {
        CheckAllMessagesImplementInterface();

        services.AddMassTransit(x =>
        {
            x.AddConsumers(typeof(ServiceCollectionExtensions).Assembly);

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(serviceBusOptions.Host, serviceBusOptions.VirtualHost, host =>
                {
                    host.Username(serviceBusOptions.UserName);
                    host.Password(serviceBusOptions.Password);
                });

                cfg.UseMessageRetry(retry => retry.Incremental(5, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1)));

                cfg.ReceiveEndpoint(serviceBusOptions.Queue, endpoint =>
                {
                    endpoint.PrefetchCount = 10;
                    endpoint.ConfigureConsumers(context);
                });
            });
        });

        return services;
    }

    /// <summary>
    /// Every consumer must handle a message that implements <see cref="IFastRequest"/>.
    /// That way nobody silently forgets to bind a message to the right queue.
    /// </summary>
    private static void CheckAllMessagesImplementInterface()
    {
        var errors = typeof(ServiceCollectionExtensions).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .SelectMany(type => type.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IConsumer<>))
                .Select(i => (Consumer: type, Message: i.GetGenericArguments()[0])))
            .Where(pair => !typeof(IFastRequest).IsAssignableFrom(pair.Message))
            .Select(pair => $"Consumer {pair.Consumer.Name} handles {pair.Message.Name}, which does not implement IFastRequest.")
            .ToList();

        if (errors.Count != 0)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine, errors));
        }
    }
}

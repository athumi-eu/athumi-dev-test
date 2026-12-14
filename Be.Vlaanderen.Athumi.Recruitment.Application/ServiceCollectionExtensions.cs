using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Be.Vlaanderen.Athumi.Recruitment.Application;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the services of the Application layer.
    /// Handlers are registered automatically by the Mediator source generator in the host.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IApplicationBus, ApplicationBus>();
        return services;
    }
}

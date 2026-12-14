namespace Be.Vlaanderen.Athumi.Recruitment.DTO.Options;

/// <summary>
/// Connection to RabbitMQ.
/// </summary>
public class ServiceBusOptions
{
    public const string ServiceBus = "ServiceBus";

    public string Host { get; set; } = "localhost";
    public string VirtualHost { get; set; } = "/";
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";

    /// <summary>Name of the queue the Processor.Api listens on.</summary>
    public string Queue { get; set; } = "recruitment-processor";
}

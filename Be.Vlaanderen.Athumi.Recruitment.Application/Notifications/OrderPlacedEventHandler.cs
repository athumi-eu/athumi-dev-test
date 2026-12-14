using Be.Vlaanderen.Athumi.Recruitment.Domain.Notifications;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Events;
using Microsoft.Extensions.Logging;

namespace Be.Vlaanderen.Athumi.Recruitment.Application.Notifications;

/// <summary>
/// Creates a notification as soon as an order is placed.
/// Called by the OrderPlacedEventConsumer in the Processor.Api.
/// </summary>
public class OrderPlacedEventHandler(
    IRecruitmentUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ILogger<OrderPlacedEventHandler> logger) : INotificationHandler<OrderPlacedEvent>
{
    public async ValueTask Handle(OrderPlacedEvent orderPlaced, CancellationToken cancellationToken)
    {
        var created = Notification.ForPlacedOrder(
            orderPlaced.OrderId,
            orderPlaced.CustomerName,
            orderPlaced.Total,
            timeProvider.GetUtcNow().UtcDateTime);

        if (!created.IsSuccess)
        {
            // Retrying does not make an invalid message valid:
            // the exception makes MassTransit move it to the error queue.
            logger.LogError(
                "Invalid OrderPlacedEvent for order {OrderId}: {Errors}",
                orderPlaced.OrderId,
                string.Join("; ", created.Errors.Select(error => error.Message)));

            created.GetDataOrThrowIfInvalid();
        }

        await unitOfWork.Notifications.Add(created.GetDataOrThrowIfInvalid(), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

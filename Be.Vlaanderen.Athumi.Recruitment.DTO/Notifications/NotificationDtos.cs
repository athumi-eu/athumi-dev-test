using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using Mediator;

namespace Be.Vlaanderen.Athumi.Recruitment.DTO.Notifications;

/// <summary>
/// Gets the 50 latest notifications, newest first.
/// </summary>
public record GetNotificationsRequest : IRequest<Result<IList<NotificationDto>>>;

/// <summary>
/// A notification for the user.
/// </summary>
public class NotificationDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

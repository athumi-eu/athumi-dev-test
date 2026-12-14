using Be.Vlaanderen.Athumi.Recruitment.Domain.Notifications;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Notifications;

namespace Be.Vlaanderen.Athumi.Recruitment.Application.Notifications;

public class GetNotificationsRequestHandler(IRecruitmentUnitOfWork unitOfWork)
    : IRequestHandler<GetNotificationsRequest, Result<IList<NotificationDto>>>
{
    public const int MaxNotifications = 50;

    public async ValueTask<Result<IList<NotificationDto>>> Handle(
        GetNotificationsRequest request,
        CancellationToken cancellationToken)
    {
        var notifications = await unitOfWork.Notifications.PageDescending(
            notification => notification.CreatedAtUtc,
            0,
            MaxNotifications,
            cancellationToken);

        return Result<IList<NotificationDto>>.Ok(notifications.Select(ToDto).ToList());
    }

    private static NotificationDto ToDto(Notification notification) => new()
    {
        Id = notification.Id,
        OrderId = notification.OrderId,
        Message = notification.Message,
        CreatedAtUtc = notification.CreatedAtUtc
    };
}

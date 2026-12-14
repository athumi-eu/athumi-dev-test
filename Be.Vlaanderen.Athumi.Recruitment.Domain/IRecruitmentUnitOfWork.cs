using Be.Vlaanderen.Athumi.Recruitment.Common.Database;
using Be.Vlaanderen.Athumi.Recruitment.Domain.Notifications;
using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain;

public interface IRecruitmentUnitOfWork : IUnitOfWork
{
    IRepository<Order, Guid> Orders { get; }

    IRepository<Notification, Guid> Notifications { get; }
}

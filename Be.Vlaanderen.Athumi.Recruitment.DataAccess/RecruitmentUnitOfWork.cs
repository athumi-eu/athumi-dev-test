using Be.Vlaanderen.Athumi.Recruitment.Common.Database;
using Be.Vlaanderen.Athumi.Recruitment.Domain;
using Be.Vlaanderen.Athumi.Recruitment.Domain.Notifications;
using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

namespace Be.Vlaanderen.Athumi.Recruitment.DataAccess;

public class RecruitmentUnitOfWork(RecruitmentContext context) : IRecruitmentUnitOfWork
{
    public IRepository<Order, Guid> Orders { get; } = new Repository<RecruitmentContext, Order, Guid>(context);

    public IRepository<Notification, Guid> Notifications { get; } =
        new Repository<RecruitmentContext, Notification, Guid>(context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}

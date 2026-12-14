namespace Be.Vlaanderen.Athumi.Recruitment.Common.Database;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

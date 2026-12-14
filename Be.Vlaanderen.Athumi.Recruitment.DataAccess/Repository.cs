using System.Linq.Expressions;
using Be.Vlaanderen.Athumi.Recruitment.Common.Database;
using Microsoft.EntityFrameworkCore;

namespace Be.Vlaanderen.Athumi.Recruitment.DataAccess;

public class Repository<TContext, TEntity, TId>(TContext context) : IRepository<TEntity, TId>
    where TContext : DbContext
    where TEntity : class
    where TId : notnull
{
    private DbSet<TEntity> Set => context.Set<TEntity>();

    public async Task Add(TEntity entity, CancellationToken cancellationToken) =>
        await Set.AddAsync(entity, cancellationToken);

    public async Task<TEntity?> Get(TId id, CancellationToken cancellationToken) =>
        await Set.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<TEntity>> Find(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken) =>
        await Set.Where(predicate).ToListAsync(cancellationToken);

    public Task<int> Count(CancellationToken cancellationToken) =>
        Set.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<TEntity>> PageDescending<TKey>(
        Expression<Func<TEntity, TKey>> orderBy,
        int skip,
        int take,
        CancellationToken cancellationToken) =>
        await Set
            .OrderByDescending(orderBy)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
}

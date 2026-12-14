using System.Linq.Expressions;

namespace Be.Vlaanderen.Athumi.Recruitment.Common.Database;

public interface IRepository<TEntity, in TId> where TEntity : class
{
    Task Add(TEntity entity, CancellationToken cancellationToken);

    Task<TEntity?> Get(TId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<TEntity>> Find(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);

    Task<int> Count(CancellationToken cancellationToken);

    /// <summary>
    /// Sorts descending by <paramref name="orderBy"/>, skips <paramref name="skip"/> items
    /// and returns at most <paramref name="take"/>.
    /// </summary>
    Task<IReadOnlyList<TEntity>> PageDescending<TKey>(
        Expression<Func<TEntity, TKey>> orderBy,
        int skip,
        int take,
        CancellationToken cancellationToken);
}

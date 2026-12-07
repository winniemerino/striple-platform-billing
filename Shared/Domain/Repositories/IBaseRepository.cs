namespace Stripe.Payments.Platform.U201621873.Shared.Domain.Repositories;

/// <summary>
/// Generic repository interface for persistence operations.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <remarks>Author: Student U201621873</remarks>
public interface IBaseRepository<TEntity> where TEntity : class
{
    Task AddAsync(TEntity entity);
    Task<TEntity?> FindByIdAsync(long id);
    Task<IEnumerable<TEntity>> ListAsync();
    void Update(TEntity entity);
    void Remove(TEntity entity);
}
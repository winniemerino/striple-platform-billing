using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U201621873.Shared.Domain.Repositories;
using Stripe.Payments.Platform.U201621873.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace Stripe.Payments.Platform.U201621873.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Base EF Core repository implementation.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <remarks>Author: Student U201621873</remarks>
public abstract class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    protected readonly AppDbContext Context;

    protected BaseRepository(AppDbContext context)
    {
        Context = context;
    }

    public async Task AddAsync(TEntity entity) => await Context.Set<TEntity>().AddAsync(entity);

    public async Task<TEntity?> FindByIdAsync(long id) => await Context.Set<TEntity>().FindAsync(id);

    public async Task<IEnumerable<TEntity>> ListAsync() => await Context.Set<TEntity>().ToListAsync();

    public void Update(TEntity entity) => Context.Set<TEntity>().Update(entity);

    public void Remove(TEntity entity) => Context.Set<TEntity>().Remove(entity);
}
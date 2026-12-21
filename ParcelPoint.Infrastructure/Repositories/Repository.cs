using Microsoft.EntityFrameworkCore;
using ParcelPoint.Infrastructure.Data;
using ParcelPoint.Infrastructure.Models;

namespace ParcelPoint.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class, IEntityModel
{
    protected readonly ParcelPointContext Context;
    protected readonly DbSet<T> Set;

    public Repository(ParcelPointContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public async Task<T> GetByIdAsync(Guid id) =>
        await Set.FindAsync(id) ?? throw new KeyNotFoundException($"{typeof(T).Name} з Id {id} не знайдено");

    public async Task<IEnumerable<T>> GetAllAsync() => await Set.AsNoTracking().ToListAsync();

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);

    public Task Update(T entity)
    {
        Set.Update(entity);
        return Task.CompletedTask;
    }

    public Task Delete(T entity)
    {
        Set.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync() => Context.SaveChangesAsync();

    public IQueryable<T> Query() => Set.AsQueryable();
}

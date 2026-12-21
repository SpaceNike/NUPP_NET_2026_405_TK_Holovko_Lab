namespace ParcelPoint.Infrastructure.Repositories;

// Шаблон «Репозиторій». Ідентифікатори сутностей у моделі мають тип Guid, тому GetByIdAsync приймає Guid
public interface IRepository<T> where T : class
{
    Task<T> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task Update(T entity);
    Task Delete(T entity);
    Task<int> SaveChangesAsync();
    IQueryable<T> Query();
}

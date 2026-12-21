using Microsoft.EntityFrameworkCore;
using ParcelPoint.Common.Services;
using ParcelPoint.Infrastructure.Models;
using ParcelPoint.Infrastructure.Repositories;

namespace ParcelPoint.Infrastructure.Services;

/// <summary>
/// Асинхронний дженерік CRUD сервіс, що працює з базою даних через репозиторій.
/// </summary>
public class RepositoryCrudService<T> : ICrudServiceAsync<T> where T : class, IEntityModel
{
    private readonly IRepository<T> _repository;

    public RepositoryCrudService(IRepository<T> repository)
    {
        _repository = repository;
    }

    public async Task<bool> CreateAsync(T element)
    {
        if (element.Id == Guid.Empty) element.Id = Guid.NewGuid();
        await _repository.AddAsync(element);
        return await _repository.SaveChangesAsync() > 0;
    }

    public Task<T> ReadAsync(Guid id) => _repository.GetByIdAsync(id);

    public Task<IEnumerable<T>> ReadAllAsync() => _repository.GetAllAsync();

    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), "Номер сторінки починається з 1");
        if (amount < 1) throw new ArgumentOutOfRangeException(nameof(amount), "Розмір сторінки має бути більше 0");
        var query = _repository.Query()
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Skip((page - 1) * amount)
            .Take(amount);
        // EF Core підтримує асинхронне читання; інші провайдери (MongoDB) читаються синхронно
        return query is IAsyncEnumerable<T> ? await query.ToListAsync() : query.ToList();
    }

    public async Task<bool> UpdateAsync(T element)
    {
        try
        {
            await _repository.Update(element);
            return await _repository.SaveChangesAsync() > 0;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    public async Task<bool> RemoveAsync(T element)
    {
        try
        {
            await _repository.Delete(element);
            return await _repository.SaveChangesAsync() > 0;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    public async Task<bool> SaveAsync()
    {
        await _repository.SaveChangesAsync();
        return true;
    }
}

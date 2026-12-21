using System.Collections;
using System.Collections.Concurrent;
using System.Text.Json;
using ParcelPoint.Common.Models;

namespace ParcelPoint.Common.Services;

/// <summary>
/// Асинхронний багатопотоково-безпечний дженерік CRUD сервіс.
/// Дані зберігаються у ConcurrentDictionary, запис у файл захищений SemaphoreSlim.
/// </summary>
public class CrudServiceAsync<T> : ICrudServiceAsync<T>, IEnumerable<T> where T : Entity
{
    private readonly ConcurrentDictionary<Guid, T> _storage = new();
    private readonly SemaphoreSlim _fileLock = new(1, 1);
    private readonly string _filePath;

    public CrudServiceAsync(string filePath)
    {
        _filePath = filePath;
    }

    public int Count => _storage.Count;

    public Task<bool> CreateAsync(T element) => Task.FromResult(_storage.TryAdd(element.Id, element));

    public Task<T> ReadAsync(Guid id) =>
        _storage.TryGetValue(id, out var element)
            ? Task.FromResult(element)
            : Task.FromException<T>(new KeyNotFoundException($"Елемент з Id {id} не знайдено"));

    public Task<IEnumerable<T>> ReadAllAsync() => Task.FromResult<IEnumerable<T>>(_storage.Values.ToList());

    // пагінація: page починається з 1
    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), "Номер сторінки починається з 1");
        if (amount < 1) throw new ArgumentOutOfRangeException(nameof(amount), "Розмір сторінки має бути більше 0");
        var result = _storage.Values
            .OrderBy(x => x.Id)
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToList();
        return Task.FromResult<IEnumerable<T>>(result);
    }

    public Task<bool> UpdateAsync(T element)
    {
        if (!_storage.TryGetValue(element.Id, out var current)) return Task.FromResult(false);
        return Task.FromResult(_storage.TryUpdate(element.Id, element, current));
    }

    public Task<bool> RemoveAsync(T element) => Task.FromResult(_storage.TryRemove(element.Id, out _));

    public async Task<bool> SaveAsync()
    {
        // лише один потік одночасно пише у файл
        await _fileLock.WaitAsync();
        try
        {
            var snapshot = _storage.Values.ToList();
            await using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, snapshot, new JsonSerializerOptions { WriteIndented = true });
            return true;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task<bool> LoadAsync()
    {
        if (!File.Exists(_filePath)) return false;
        await _fileLock.WaitAsync();
        try
        {
            await using var stream = File.OpenRead(_filePath);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(stream) ?? new List<T>();
            _storage.Clear();
            foreach (var item in items) _storage[item.Id] = item;
            return true;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public IEnumerator<T> GetEnumerator() => _storage.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

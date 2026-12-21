using System.Text.Json;
using ParcelPoint.Common.Models;

namespace ParcelPoint.Common.Services;

/// <summary>
/// Дженерік CRUD сервіс, що зберігає дані у словнику Dictionary&lt;Guid, T&gt;.
/// </summary>
public class CrudService<T> : ICrudService<T> where T : Entity
{
    private readonly Dictionary<Guid, T> _storage = new();

    public int Count => _storage.Count;

    public void Create(T element)
    {
        if (_storage.ContainsKey(element.Id))
            throw new InvalidOperationException($"Елемент з Id {element.Id} вже існує");
        _storage[element.Id] = element;
    }

    public T Read(Guid id) =>
        _storage.TryGetValue(id, out var element)
            ? element
            : throw new KeyNotFoundException($"Елемент з Id {id} не знайдено");

    public IEnumerable<T> ReadAll() => _storage.Values.ToList();

    public void Update(T element)
    {
        if (!_storage.ContainsKey(element.Id))
            throw new KeyNotFoundException($"Елемент з Id {element.Id} не знайдено");
        _storage[element.Id] = element;
    }

    public void Remove(T element) => _storage.Remove(element.Id);

    // додаткове завдання: збереження у файл у вигляді JSON
    public void Save(string filePath)
    {
        var json = JsonSerializer.Serialize(_storage.Values.ToList(), new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

    // додаткове завдання: завантаження з файлу
    public void Load(string filePath)
    {
        if (!File.Exists(filePath)) throw new FileNotFoundException(filePath);
        var items = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(filePath)) ?? new List<T>();
        _storage.Clear();
        foreach (var item in items) _storage[item.Id] = item;
    }
}

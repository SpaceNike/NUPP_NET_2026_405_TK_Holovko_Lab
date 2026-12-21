# ParcelPoint

Лабораторні роботи з дисципліни «Технології на платформі .NET».
Виконав: Головко Денис, група 405.

Тематика: **ParcelPoint**, мережа пунктів видачі замовлень (клієнти, кур'єри, пункти видачі, поштомати, посилки).

## ЛР1. Основи C#, ООП, базові конструкції

- `ParcelPoint.Common` — модель: `Entity` → `Person` → `Customer`, `Courier`; `Entity` → `PickupPoint` → `ParcelLocker`; `Parcel`.
  Методи, конструктори, статичні поля і конструктори, делегат `ParcelStatusChangedHandler` і подія `StatusChanged`,
  статичний метод `Parcel.GenerateTrackingNumber()`, методи розширення у `Extensions/ParcelExtensions.cs`.
- `CrudService<T>` реалізує `ICrudService<T>` і зберігає дані у `Dictionary<Guid, T>`.
  Додаткове завдання: `Save(filePath)` / `Load(filePath)` (JSON).
- `ParcelPoint.Console` — демонстрація роботи CRUD сервісу.
- Результати запуску: `docs/Lab1-Results.pdf`.

```
dotnet run --project ParcelPoint.Console
```

## ЛР2. Багатопотоковість, асинхронність, IEnumerable, LINQ

- `CrudServiceAsync<T>` реалізує `ICrudServiceAsync<T>` та `IEnumerable<T>`: `ConcurrentDictionary`, пагінація
  `ReadAllAsync(page, amount)`, асинхронне збереження у файл, захищене `SemaphoreSlim`.
- Статичні методи `CreateNew()` у класах моделі генерують випадкові дані.
- Консольний застосунок паралельно (`Parallel.For`, `Parallel.ForEachAsync`) створює 5000 об'єктів, рахує min/max/avg
  через LINQ і зберігає колекції у файли. Приклади примітивів синхронізації: `lock`, `Semaphore`, `AutoResetEvent`,
  `ManualResetEventSlim`, `Interlocked` (`ParcelPoint.Console/Demo/SyncPrimitivesDemo.cs`).
- Додаткове завдання: модульні тести xUnit у `ParcelPoint.Tests`.
- Результати: `docs/Lab2-Results.pdf`.

```
dotnet run --project ParcelPoint.Console
dotnet test
```

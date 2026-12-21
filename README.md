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

## ЛР3. Entity Framework Core

- `ParcelPoint.Infrastructure/Models` — моделі БД (`CustomerModel`, `CourierModel`, `PickupPointModel`, `ParcelLockerModel`,
  `ParcelModel`, `LoyaltyCardModel`). Наслідування Table-per-Type, зв'язки 1:1 (клієнт ↔ бонусна картка),
  1:N (клієнт/пункт/кур'єр ↔ посилки), N:M (кур'єри ↔ пункти видачі).
- `ParcelPointContext` (Fluent API), міграції у `ParcelPoint.Infrastructure/Migrations`, база SQLite `parcelpoint.db`.
- Шаблон «Репозиторій»: `IRepository<T>`, `Repository<T>`; CRUD сервіс `RepositoryCrudService<T>` працює через репозиторій.
- Додаткове завдання: `ParcelPoint.Nosql` — `MongoRepository<T>` для MongoDB.
- Результати, скріншоти БД та ERD: `docs/Lab3-Results.pdf`.

```
dotnet ef database update -p ParcelPoint.Infrastructure -s ParcelPoint.Console
dotnet run --project ParcelPoint.Console
```

## ЛР4. ASP.NET Core Web API

- `ParcelPoint.REST` — контролери `api/customers`, `api/parcels`, `api/pickup-points` з CRUD операціями,
  власні моделі запитів і відповідей у `Models`, правильні HTTP методи та коди (200, 201, 204, 400, 404, 409).
  CRUD сервіси, репозиторії та контекст впроваджуються через вбудований DI. Swagger: `/swagger`.
- Додаткове завдання: `ParcelPoint.MVC` — ASP.NET MVC застосунок, сторінки згенеровані `dotnet aspnet-codegenerator`.
- Результати запитів: `docs/Lab4-Results.pdf`.

```
dotnet run --project ParcelPoint.REST --urls http://localhost:5080
dotnet run --project ParcelPoint.MVC
```

## ЛР5. ASP.NET Core Identity

- `UserModel : IdentityUser`, `ParcelPointContext : IdentityDbContext<UserModel>`, міграція `AddIdentity`.
- Вбудовані кінцеві точки Identity: `POST /api/auth/register`, `POST /api/auth/login` (Bearer токен), `POST /api/auth/refresh`.
- Ролі: `Admin`, `Operator`, `Courier`, `Customer`. Публічно доступні перегляд пунктів видачі та відстеження посилки,
  решта кінцевих точок вимагає токен і відповідну роль (`[Authorize(Roles = ...)]`).
- Тестовий адміністратор для середовища Development задається у `ParcelPoint.REST/appsettings.Development.json`.
- Результати запитів: `docs/Lab5-Results.pdf`.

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

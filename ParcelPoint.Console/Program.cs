using System.Text;
using Microsoft.EntityFrameworkCore;
using ParcelPoint.Common.Models;
using ParcelPoint.Infrastructure.Data;
using ParcelPoint.Infrastructure.Models;
using ParcelPoint.Infrastructure.Repositories;
using ParcelPoint.Infrastructure.Services;
using ParcelPoint.Nosql;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("=== ParcelPoint: робота з базою даних через EF Core, репозиторій та CRUD сервіс (ЛР3) ===\n");

var options = new DbContextOptionsBuilder<ParcelPointContext>()
    .UseSqlite(DbPaths.DefaultConnectionString)
    .Options;
await using var context = new ParcelPointContext(options);

// застосування міграцій до бази SQLite
await context.Database.MigrateAsync();
var applied = await context.Database.GetAppliedMigrationsAsync();
Console.WriteLine($"База даних: {Path.Combine(DbPaths.SolutionRoot(), DbPaths.FileName)}");
Console.WriteLine($"Застосовані міграції: {string.Join(", ", applied)}\n");

// CRUD сервіси поверх репозиторіїв
var customers = new RepositoryCrudService<CustomerModel>(new Repository<CustomerModel>(context));
var couriers = new RepositoryCrudService<CourierModel>(new Repository<CourierModel>(context));
var points = new RepositoryCrudService<PickupPointModel>(new Repository<PickupPointModel>(context));
var parcels = new RepositoryCrudService<ParcelModel>(new Repository<ParcelModel>(context));
var cards = new RepositoryCrudService<LoyaltyCardModel>(new Repository<LoyaltyCardModel>(context));

// 1. Заповнення бази, якщо вона порожня (доменні об'єкти з ЛР2 через CreateNew -> моделі БД)
if (!await context.Customers.AnyAsync())
{
    Console.WriteLine("База порожня, заповнюю тестовими даними через CRUD сервіси...");
    var pointList = new List<PickupPointModel>
    {
        new PickupPoint("Полтава", "вул. Соборності, 24", 300).ToModel(),
        new PickupPoint("Полтава", "вул. Європейська, 112", 220, 8, 21).ToModel(),
    };
    pointList.AddRange(Enumerable.Range(0, 4).Select(_ => ParcelLocker.CreateNew().ToModel()));
    foreach (var p in pointList) await points.CreateAsync(p);

    var courierList = Enumerable.Range(0, 5).Select(_ => Courier.CreateNew().ToModel()).ToList();
    for (int i = 0; i < courierList.Count; i++)
    {
        // багато-до-багатьох: кожен кур'єр обслуговує 2-3 пункти
        courierList[i].PickupPoints.AddRange(pointList.Skip(i).Take(2 + i % 2));
        await couriers.CreateAsync(courierList[i]);
    }

    var customerList = Enumerable.Range(0, 20).Select(_ => Customer.CreateNew().ToModel()).ToList();
    for (int i = 0; i < customerList.Count; i++)
    {
        await customers.CreateAsync(customerList[i]);
        // один-до-одного: бонусна картка для кожного другого клієнта
        if (i % 2 == 0)
            await cards.CreateAsync(new LoyaltyCardModel
            {
                CardNumber = $"4410{Random.Shared.Next(10000000, 99999999)}",
                IssuedAt = DateTime.Today.AddDays(-Random.Shared.Next(1, 700)),
                Level = customerList[i].LoyaltyPoints > 300 ? "Gold" : "Basic",
                CustomerId = customerList[i].Id
            });
    }

    var statuses = Enum.GetValues<ParcelStatus>();
    for (int i = 0; i < 60; i++)
    {
        var domain = Parcel.CreateNew();
        var model = domain.ToModel();
        model.CustomerId = customerList[Random.Shared.Next(customerList.Count)].Id;
        model.PickupPointId = pointList[Random.Shared.Next(pointList.Count)].Id;
        model.CourierId = i % 6 == 0 ? null : courierList[Random.Shared.Next(courierList.Count)].Id;
        model.Status = statuses[Random.Shared.Next(statuses.Length)];
        model.CreatedAt = DateTime.Today.AddDays(-Random.Shared.Next(0, 30));
        await parcels.CreateAsync(model);
    }
    context.ChangeTracker.Clear();
    Console.WriteLine("Готово.\n");
}

// 2. Кількість записів у таблицях
Console.WriteLine("Кількість записів у таблицях:");
Console.WriteLine($"  People: {await context.People.CountAsync()} (Customers {await context.Customers.CountAsync()}, Couriers {await context.Couriers.CountAsync()})");
Console.WriteLine($"  PickupPoints: {await context.PickupPoints.CountAsync()} (з них ParcelLockers {await context.ParcelLockers.CountAsync()})");
Console.WriteLine($"  LoyaltyCards: {await context.LoyaltyCards.CountAsync()}");
Console.WriteLine($"  Parcels: {await context.Parcels.CountAsync()}\n");

// 3. ReadAllAsync з пагінацією
Console.WriteLine("ReadAllAsync(page: 2, amount: 5) для клієнтів:");
foreach (var c in await customers.ReadAllAsync(2, 5))
    Console.WriteLine($"  {c.FullName,-20} {c.Email,-22} бали {c.LoyaltyPoints}");

// 4. Зв'язки: один-до-одного, один-до-багатьох, багато-до-багатьох
Console.WriteLine("\nКлієнти з бонусною карткою (1:1) та кількістю посилок (1:N):");
var withCards = await context.Customers.AsNoTracking()
    .Include(c => c.LoyaltyCard).Include(c => c.Parcels)
    .Where(c => c.LoyaltyCard != null)
    .OrderByDescending(c => c.Parcels.Count).Take(5).ToListAsync();
foreach (var c in withCards)
    Console.WriteLine($"  {c.FullName,-20} картка {c.LoyaltyCard!.CardNumber} ({c.LoyaltyCard.Level}), посилок {c.Parcels.Count}");

Console.WriteLine("\nКур'єри та пункти, які вони обслуговують (N:M):");
var courierPoints = await context.Couriers.AsNoTracking().Include(c => c.PickupPoints).ToListAsync();
foreach (var c in courierPoints)
    Console.WriteLine($"  {c.FullName,-20} -> {string.Join("; ", c.PickupPoints.Select(p => $"{p.City}, {p.Address}"))}");

Console.WriteLine("\nПункти видачі (TPT: PickupPoints + ParcelLockers) з кількістю посилок:");
var pointStats = await context.PickupPoints.AsNoTracking()
    .Select(p => new { p, Count = p.Parcels.Count, IsLocker = p is ParcelLockerModel })
    .ToListAsync();
foreach (var x in pointStats)
    Console.WriteLine($"  {(x.IsLocker ? "Поштомат" : "Пункт   ")} {x.p.City,-10} {x.p.Address,-28} посилок {x.Count}");

Console.WriteLine("\nПосилки за статусами:");
foreach (var g in await context.Parcels.GroupBy(p => p.Status).Select(g => new { g.Key, Count = g.Count(), Weight = g.Sum(p => p.WeightKg) }).ToListAsync())
    Console.WriteLine($"  {g.Key,-10} {g.Count,3} шт., вага {g.Weight:F1} кг");

// 5. ReadAsync / UpdateAsync / CreateAsync / RemoveAsync
var someParcel = (await parcels.ReadAllAsync(1, 1)).First();
var parcel = await parcels.ReadAsync(someParcel.Id);
Console.WriteLine($"\nReadAsync: посилка {parcel.TrackingNumber}, статус {parcel.Status}");
parcel.Status = ParcelStatus.PickedUp;
Console.WriteLine($"UpdateAsync (статус -> PickedUp): {await parcels.UpdateAsync(parcel)}");
context.ChangeTracker.Clear();
Console.WriteLine($"Перевірка з БД: {(await parcels.ReadAsync(parcel.Id)).Status}");

var tmpCustomer = Customer.CreateNew().ToModel();
Console.WriteLine($"CreateAsync (новий клієнт {tmpCustomer.FullName}): {await customers.CreateAsync(tmpCustomer)}");
Console.WriteLine($"RemoveAsync (цей самий клієнт): {await customers.RemoveAsync(tmpCustomer)}");
Console.WriteLine($"SaveAsync: {await customers.SaveAsync()}");

// 6. Додаткове завдання: той самий CRUD сервіс поверх MongoDB
Console.WriteLine("\n--- Додаткове завдання: репозиторій MongoDB (ParcelPoint.Nosql) ---");
var mongo = MongoFactory.TryConnect(Environment.GetEnvironmentVariable("MONGO_CONNECTION") ?? "mongodb://localhost:27017");
if (mongo == null)
{
    Console.WriteLine("MongoDB недоступна (mongodb://localhost:27017), цей крок пропущено.");
}
else
{
    await mongo.DropCollectionAsync("Customers");
    await mongo.DropCollectionAsync("Parcels");
    var mongoCustomers = new RepositoryCrudService<CustomerModel>(new MongoRepository<CustomerModel>(mongo, "Customers"));
    var mongoParcels = new RepositoryCrudService<ParcelModel>(new MongoRepository<ParcelModel>(mongo, "Parcels"));
    var sqlCustomers = await context.Customers.AsNoTracking().Take(5).ToListAsync();
    foreach (var c in sqlCustomers) await mongoCustomers.CreateAsync(c);
    var ids = sqlCustomers.Select(c => c.Id).ToList();
    foreach (var p in await context.Parcels.AsNoTracking().Where(p => ids.Contains(p.CustomerId)).ToListAsync())
        await mongoParcels.CreateAsync(p);
    Console.WriteLine($"У MongoDB скопійовано клієнтів: {(await mongoCustomers.ReadAllAsync()).Count()}, посилок: {(await mongoParcels.ReadAllAsync()).Count()}");
    var mc = (await mongoCustomers.ReadAllAsync(1, 3)).ToList();
    foreach (var c in mc) Console.WriteLine($"  Mongo: {c.Id} {c.FullName} {c.Email}");
    var first = mc.First();
    first.LoyaltyPoints += 100;
    await mongoCustomers.UpdateAsync(first);
    Console.WriteLine($"  UpdateAsync у MongoDB: бали {first.FullName} -> {(await mongoCustomers.ReadAsync(first.Id)).LoyaltyPoints}");
}

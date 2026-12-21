using System.Diagnostics;
using System.Text;
using ParcelPoint.Common.Extensions;
using ParcelPoint.Common.Models;
using ParcelPoint.Common.Services;
using ParcelPoint.Demo;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("=== ParcelPoint: асинхронний потокобезпечний CRUD сервіс (ЛР2) ===\n");

var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
Directory.CreateDirectory(dataDir);

var customers = new CrudServiceAsync<Customer>(Path.Combine(dataDir, "customers.json"));
var couriers = new CrudServiceAsync<Courier>(Path.Combine(dataDir, "couriers.json"));
var lockers = new CrudServiceAsync<ParcelLocker>(Path.Combine(dataDir, "lockers.json"));
var parcels = new CrudServiceAsync<Parcel>(Path.Combine(dataDir, "parcels.json"));

const int N = 1000;
var sw = Stopwatch.StartNew();

// 1. Паралельне створення об'єктів через клас Parallel та статичні методи CreateNew
Parallel.For(0, N, _ => customers.CreateAsync(Customer.CreateNew()).GetAwaiter().GetResult());
Parallel.For(0, N, _ => couriers.CreateAsync(Courier.CreateNew()).GetAwaiter().GetResult());
Parallel.For(0, N, _ => lockers.CreateAsync(ParcelLocker.CreateNew()).GetAwaiter().GetResult());
await Parallel.ForEachAsync(Enumerable.Range(0, 2 * N),
    new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount },
    async (_, _) => await parcels.CreateAsync(Parcel.CreateNew()));
sw.Stop();

Console.WriteLine($"Паралельно створено за {sw.ElapsedMilliseconds} мс:");
Console.WriteLine($"  клієнтів {customers.Count}, кур'єрів {couriers.Count}, поштоматів {lockers.Count}, посилок {parcels.Count}");
Console.WriteLine($"  Entity.TotalCreated = {Entity.TotalCreated} (лічильник інкрементується через Interlocked)\n");

// 2. Статистика через LINQ (сервіс реалізує IEnumerable<T>)
static void Stat(string title, IEnumerable<double> values, string unit) =>
    Console.WriteLine($"  {title,-32} min {values.Min(),10:F2}   max {values.Max(),10:F2}   avg {values.Average(),10:F2} {unit}");

Console.WriteLine("Мінімальні, максимальні та середні значення:");
Stat("Посилки: вага", parcels.Select(p => p.WeightKg), "кг");
Stat("Посилки: оголошена вартість", parcels.Select(p => (double)p.DeclaredValue), "грн");
Stat("Посилки: вартість доставки", parcels.Select(p => (double)p.CalculateDeliveryPrice()), "грн");
Stat("Клієнти: бонусні бали", customers.Select(c => (double)c.LoyaltyPoints), "балів");
Stat("Клієнти: вік", customers.Select(c => (double)c.GetAge(DateTime.Today)), "років");
Stat("Кур'єри: рейтинг", couriers.Select(c => c.Rating), "");
Stat("Кур'єри: доставлено посилок", couriers.Select(c => (double)c.DeliveredCount), "шт.");
Stat("Поштомати: кількість комірок", lockers.Select(l => (double)l.CellsCount), "шт.");
Stat("Поштомати: вільних комірок", lockers.Select(l => (double)l.FreeCells), "шт.");

Console.WriteLine("\nLINQ запити:");
var insured = parcels.Count(p => p.NeedsInsurance());
Console.WriteLine($"  Посилок, що потребують страховки (> 1000 грн): {insured}");
var heavy = parcels.Where(p => p.WeightKg > 25).OrderByDescending(p => p.WeightKg).Take(3);
Console.WriteLine("  Три найважчі посилки:");
Console.WriteLine(heavy.ToShortList());
Console.WriteLine("  Поштомати по містах:");
foreach (var g in lockers.GroupBy(l => l.City).OrderByDescending(g => g.Count()))
    Console.WriteLine($"    {g.Key,-10} {g.Count(),4} поштоматів, комірок усього {g.Sum(l => l.CellsCount)}");
var totalWeight = parcels.Aggregate(0.0, (acc, p) => acc + p.WeightKg);
Console.WriteLine($"  Сумарна вага усіх посилок (Aggregate): {totalWeight:F1} кг");

// 3. Пагінація
Console.WriteLine("\nПагінація: посилки, сторінка 3 по 5 елементів:");
Console.WriteLine((await parcels.ReadAllAsync(3, 5)).ToShortList());

// 4. Read / Update / Remove
var first = parcels.First();
var read = await parcels.ReadAsync(first.Id);
read.ChangeStatus(ParcelStatus.Arrived);
Console.WriteLine($"\nUpdateAsync: {await parcels.UpdateAsync(read)} -> {(await parcels.ReadAsync(first.Id)).Describe()}");
Console.WriteLine($"RemoveAsync: {await parcels.RemoveAsync(read)}, залишилось посилок {parcels.Count}");

// 5. Збереження згенерованої колекції у файли (паралельно, запис захищений SemaphoreSlim)
var saved = await Task.WhenAll(customers.SaveAsync(), couriers.SaveAsync(), lockers.SaveAsync(), parcels.SaveAsync(), parcels.SaveAsync());
Console.WriteLine($"\nSaveAsync: усі файли збережено = {saved.All(x => x)}");
foreach (var f in Directory.GetFiles(dataDir).OrderBy(f => f))
    Console.WriteLine($"  {Path.GetFileName(f),-16} {new FileInfo(f).Length / 1024,6} КБ");

var check = new CrudServiceAsync<Parcel>(Path.Combine(dataDir, "parcels.json"));
await check.LoadAsync();
Console.WriteLine($"Перевірка: з parcels.json завантажено {check.Count} посилок\n");

// 6. Примітиви синхронізації
Console.WriteLine("Примітиви синхронізації:");
SyncPrimitivesDemo.RunAll();

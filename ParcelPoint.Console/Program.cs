using System.Text;
using ParcelPoint.Common.Extensions;
using ParcelPoint.Common.Models;
using ParcelPoint.Common.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("=== ParcelPoint: демонстрація CRUD сервісу (ЛР1) ===\n");

// 1. Сервіси для кожного типу сутностей
var customers = new CrudService<Customer>();
var couriers = new CrudService<Courier>();
var points = new CrudService<PickupPoint>();
var parcels = new CrudService<Parcel>();

// 2. Create
var anna = new Customer("Анна Коваль", "+380501112233", new DateTime(2001, 4, 12), "anna.koval@ukr.net");
var ivan = new Customer("Іван Мельник", "+380674445566", new DateTime(1998, 11, 3), "ivan.melnyk@gmail.com");
customers.Create(anna);
customers.Create(ivan);

var oleh = new Courier("Олег Бондар", "+380937778899", new DateTime(1995, 6, 21), "фургон");
couriers.Create(oleh);

var point = new PickupPoint("Полтава", "вул. Соборності, 24", 300);
var locker = new ParcelLocker("Полтава", "вул. Шевченка, 5 (ТЦ Київ)", 48, hasCardPayment: true);
points.Create(point);
points.Create(locker);

var p1 = new Parcel(2.4, 850m, anna.Id, point.Id) { CourierId = oleh.Id };
var p2 = new Parcel(0.7, 2400m, ivan.Id, locker.Id) { CourierId = oleh.Id };
var p3 = new Parcel(5.1, 300m, anna.Id, locker.Id);
foreach (var p in new[] { p1, p2, p3 })
{
    // підписка на подію
    p.StatusChanged += (parcel, oldStatus, newStatus) =>
        Console.WriteLine($"  [подія] {parcel.TrackingNumber}: {oldStatus} -> {newStatus}");
    parcels.Create(p);
}

Console.WriteLine("Клієнти після Create:");
Console.WriteLine(customers.ReadAll().ToShortList());
Console.WriteLine("Кур'єри:");
Console.WriteLine(couriers.ReadAll().ToShortList());
Console.WriteLine("Пункти видачі (PickupPoint та ParcelLocker в одному сервісі):");
Console.WriteLine(points.ReadAll().ToShortList());
Console.WriteLine("Посилки:");
Console.WriteLine(parcels.ReadAll().ToShortList());

// 3. Read
Console.WriteLine($"\nRead за Id {p2.Id}:");
var found = parcels.Read(p2.Id);
Console.WriteLine($"  {found}");
Console.WriteLine($"  Потрібна страховка (метод розширення): {(found.NeedsInsurance() ? "так" : "ні")}");
Console.WriteLine($"  Вартість доставки: {found.CalculateDeliveryPrice()} грн");

// 4. Зміна статусів (події)
Console.WriteLine("\nЗміна статусів посилок:");
p1.ChangeStatus(ParcelStatus.InTransit);
p1.ChangeStatus(ParcelStatus.Arrived);
p2.ChangeStatus(ParcelStatus.InTransit);
oleh.RegisterDelivery(4.0);
p1.ChangeStatus(ParcelStatus.PickedUp);
anna.AddPointsForParcel();
locker.TryOccupyCell();

// 5. Update
anna.Phone = "+380509990000";
customers.Update(anna);
couriers.Update(oleh);
points.Update(locker);
Console.WriteLine("\nПісля Update:");
Console.WriteLine($"  {customers.Read(anna.Id)}");
Console.WriteLine($"  {couriers.Read(oleh.Id)}");
Console.WriteLine($"  {points.Read(locker.Id)}");
Console.WriteLine($"  Вік клієнта {anna.FullName}: {anna.GetAge(DateTime.Today)} років");
Console.WriteLine($"  Пункт {point.Address} відкритий о 21:00? {(point.IsOpenAt(21) ? "так" : "ні")}");
Console.WriteLine($"  Поштомат відкритий о 03:00? {(locker.IsOpenAt(3) ? "так" : "ні")}");

// 6. Remove
parcels.Remove(p3);
Console.WriteLine($"\nПісля Remove посилки {p3.TrackingNumber} залишилось посилок: {parcels.Count}");
Console.WriteLine(parcels.ReadAll().ToShortList());
try
{
    parcels.Read(p3.Id);
}
catch (KeyNotFoundException ex)
{
    Console.WriteLine($"  Read видаленої посилки: {ex.Message}");
}

// 7. Додаткове завдання: Save / Load
var file = Path.Combine(AppContext.BaseDirectory, "customers.json");
customers.Save(file);
var restored = new CrudService<Customer>();
restored.Load(file);
Console.WriteLine($"\nДодаткове завдання: збережено у {Path.GetFileName(file)} та завантажено назад {restored.Count} клієнтів:");
Console.WriteLine(restored.ReadAll().ToShortList());
var parcelsFile = Path.Combine(AppContext.BaseDirectory, "parcels.json");
parcels.Save(parcelsFile);
var restoredParcels = new CrudService<Parcel>();
restoredParcels.Load(parcelsFile);
Console.WriteLine($"Посилки після Load ({restoredParcels.Count}):");
Console.WriteLine(restoredParcels.ReadAll().ToShortList());

Console.WriteLine($"\nУсього створено сутностей (статичне поле Entity.TotalCreated): {Entity.TotalCreated}");

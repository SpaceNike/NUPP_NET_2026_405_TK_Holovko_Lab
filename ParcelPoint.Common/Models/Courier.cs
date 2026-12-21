namespace ParcelPoint.Common.Models;

/// <summary>
/// Кур'єр, який привозить посилки в пункт видачі.
/// </summary>
public class Courier : Person
{
    public string VehicleType { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int DeliveredCount { get; set; }

    // конструктор
    public Courier() { }

    // конструктор
    public Courier(string fullName, string phone, DateTime birthDate, string vehicleType)
        : base(fullName, phone, birthDate)
    {
        VehicleType = vehicleType;
        Rating = 5.0;
    }

    // метод
    public void RegisterDelivery(double customerScore)
    {
        DeliveredCount++;
        Rating = Math.Round((Rating * (DeliveredCount - 1) + customerScore) / DeliveredCount, 2);
    }

    public override string Describe() => base.Describe() + $", транспорт: {VehicleType}, рейтинг {Rating}";

    // статичний метод: створює кур'єра зі згенерованими даними
    public static Courier CreateNew() =>
        new(RandomData.Name(), RandomData.Phone(), RandomData.BirthDate(), RandomData.Vehicle())
        {
            Rating = Math.Round(3 + RandomData.Rnd.NextDouble() * 2, 2),
            DeliveredCount = RandomData.Rnd.Next(0, 2000)
        };
}

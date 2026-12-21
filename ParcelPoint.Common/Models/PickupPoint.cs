namespace ParcelPoint.Common.Models;

/// <summary>
/// Пункт видачі замовлень.
/// </summary>
public class PickupPoint : Entity
{
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int OpenHour { get; set; }
    public int CloseHour { get; set; }

    // конструктор
    public PickupPoint() { }

    // конструктор
    public PickupPoint(string city, string address, int capacity, int openHour = 9, int closeHour = 20)
    {
        City = city;
        Address = address;
        Capacity = capacity;
        OpenHour = openHour;
        CloseHour = closeHour;
    }

    // метод
    public bool IsOpenAt(int hour) => hour >= OpenHour && hour < CloseHour;

    public override string Describe() => $"{GetType().Name}: {City}, {Address} (місткість {Capacity}, {OpenHour}:00-{CloseHour}:00)";

    // статичний метод: створює пункт видачі зі згенерованими даними
    public static PickupPoint CreateNew() =>
        new(RandomData.City(), RandomData.Address(), RandomData.Rnd.Next(50, 600), RandomData.Rnd.Next(7, 10), RandomData.Rnd.Next(19, 23));
}

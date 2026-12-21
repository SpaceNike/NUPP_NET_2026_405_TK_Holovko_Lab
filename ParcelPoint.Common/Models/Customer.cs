namespace ParcelPoint.Common.Models;

/// <summary>
/// Клієнт, який отримує посилки в пункті видачі.
/// </summary>
public class Customer : Person
{
    // статичне поле: бонус за кожну отриману посилку
    public static readonly int PointsPerParcel;

    // статичний конструктор
    static Customer()
    {
        PointsPerParcel = 10;
    }

    public string Email { get; set; } = string.Empty;
    public int LoyaltyPoints { get; set; }
    public DateTime RegisteredAt { get; set; }

    // конструктор
    public Customer() { RegisteredAt = DateTime.Now; }

    // конструктор
    public Customer(string fullName, string phone, DateTime birthDate, string email)
        : base(fullName, phone, birthDate)
    {
        Email = email;
        RegisteredAt = DateTime.Now;
    }

    // метод
    public void AddPointsForParcel() => LoyaltyPoints += PointsPerParcel;

    public override string Describe() => base.Describe() + $", {Email}, бали: {LoyaltyPoints}";

    // статичний метод: створює клієнта зі згенерованими даними
    public static Customer CreateNew()
    {
        var name = RandomData.Name();
        return new Customer(name, RandomData.Phone(), RandomData.BirthDate(), $"user{RandomData.Rnd.Next(10000, 99999)}@ukr.net")
        {
            LoyaltyPoints = RandomData.Rnd.Next(0, 500)
        };
    }
}

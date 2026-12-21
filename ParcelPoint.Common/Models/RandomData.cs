namespace ParcelPoint.Common.Models;

/// <summary>
/// Потокобезпечний генератор випадкових даних для методів CreateNew.
/// </summary>
internal static class RandomData
{
    private static readonly string[] FirstNames = { "Анна", "Іван", "Олена", "Максим", "Софія", "Дмитро", "Марія", "Андрій", "Юлія", "Богдан" };
    private static readonly string[] LastNames = { "Коваль", "Мельник", "Шевченко", "Бондар", "Ткаченко", "Кравченко", "Олійник", "Лисенко", "Гончар", "Савчук" };
    private static readonly string[] Cities = { "Полтава", "Київ", "Харків", "Львів", "Дніпро", "Кременчук" };
    private static readonly string[] Streets = { "Соборності", "Шевченка", "Європейська", "Небесної Сотні", "Котляревського", "Пушкарівська" };
    private static readonly string[] Vehicles = { "фургон", "легковик", "скутер", "велосипед" };

    // Random.Shared є потокобезпечним
    public static Random Rnd => Random.Shared;

    public static string Name() => $"{Pick(FirstNames)} {Pick(LastNames)}";
    public static string Phone() => $"+38050{Rnd.Next(1000000, 9999999)}";
    public static string City() => Pick(Cities);
    public static string Address() => $"вул. {Pick(Streets)}, {Rnd.Next(1, 150)}";
    public static string Vehicle() => Pick(Vehicles);
    public static DateTime BirthDate() => new DateTime(Rnd.Next(1965, 2006), Rnd.Next(1, 13), Rnd.Next(1, 29));
    public static T Pick<T>(T[] items) => items[Rnd.Next(items.Length)];
}

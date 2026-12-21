namespace ParcelPoint.Common.Models;

/// <summary>
/// Абстрактна людина в системі пункту видачі: від неї наслідуються клієнт і кур'єр.
/// </summary>
public abstract class Person : Entity
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    // конструктор
    protected Person() { }

    // конструктор
    protected Person(string fullName, string phone, DateTime birthDate)
    {
        FullName = fullName;
        Phone = phone;
        BirthDate = birthDate;
    }

    // метод
    public int GetAge(DateTime today)
    {
        var age = today.Year - BirthDate.Year;
        if (BirthDate.Date > today.AddYears(-age)) age--;
        return age;
    }

    public override string Describe() => $"{GetType().Name}: {FullName}, тел. {Phone}";
}

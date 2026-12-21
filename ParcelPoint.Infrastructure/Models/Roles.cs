namespace ParcelPoint.Infrastructure.Models;

public static class Roles
{
    public const string Admin = "Admin";          // адміністратор: керує пунктами, користувачами, видаляє дані
    public const string Operator = "Operator";    // оператор пункту: реєструє клієнтів і посилки
    public const string Courier = "Courier";      // кур'єр: змінює статус посилок під час доставки
    public const string Customer = "Customer";    // клієнт: переглядає власні посилки

    public static readonly string[] All = { Admin, Operator, Courier, Customer };
}

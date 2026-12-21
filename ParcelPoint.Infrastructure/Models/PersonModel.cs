namespace ParcelPoint.Infrastructure.Models;

// Базова таблиця People; Customers та Couriers зберігаються окремими таблицями (Table-per-Type)
public abstract class PersonModel : IEntityModel
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
}

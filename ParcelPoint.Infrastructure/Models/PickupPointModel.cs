namespace ParcelPoint.Infrastructure.Models;

public class PickupPointModel : IEntityModel
{
    public Guid Id { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int OpenHour { get; set; }
    public int CloseHour { get; set; }

    public List<ParcelModel> Parcels { get; set; } = new();
    public List<CourierModel> Couriers { get; set; } = new();
}

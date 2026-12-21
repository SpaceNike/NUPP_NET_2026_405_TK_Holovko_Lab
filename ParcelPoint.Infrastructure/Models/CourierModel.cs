namespace ParcelPoint.Infrastructure.Models;

public class CourierModel : PersonModel
{
    public string VehicleType { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int DeliveredCount { get; set; }

    // один-до-багатьох: кур'єр доставляє багато посилок
    public List<ParcelModel> Parcels { get; set; } = new();

    // багато-до-багатьох: кур'єр обслуговує кілька пунктів, пункт обслуговують кілька кур'єрів
    public List<PickupPointModel> PickupPoints { get; set; } = new();
}

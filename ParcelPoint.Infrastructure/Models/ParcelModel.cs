using ParcelPoint.Common.Models;

namespace ParcelPoint.Infrastructure.Models;

public class ParcelModel : IEntityModel
{
    public Guid Id { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
    public double WeightKg { get; set; }
    public decimal DeclaredValue { get; set; }
    public ParcelStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public Guid CustomerId { get; set; }
    public CustomerModel? Customer { get; set; }

    public Guid PickupPointId { get; set; }
    public PickupPointModel? PickupPoint { get; set; }

    public Guid? CourierId { get; set; }
    public CourierModel? Courier { get; set; }
}

using System.ComponentModel.DataAnnotations;
using ParcelPoint.Common.Models;

namespace ParcelPoint.REST.Models;

/// <summary>Посилка у відповіді API.</summary>
public class ParcelModel
{
    public Guid Id { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
    public double WeightKg { get; set; }
    public decimal DeclaredValue { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Guid CustomerId { get; set; }
    public Guid PickupPointId { get; set; }
    public Guid? CourierId { get; set; }
}

/// <summary>Дані для створення посилки. Трек-номер і статус сервер призначає сам.</summary>
public class ParcelCreateModel
{
    [Range(0.01, 30)]
    public double WeightKg { get; set; }

    [Range(0, 1_000_000)]
    public decimal DeclaredValue { get; set; }

    [Required]
    public Guid CustomerId { get; set; }

    [Required]
    public Guid PickupPointId { get; set; }

    public Guid? CourierId { get; set; }
}

/// <summary>Зміна статусу посилки.</summary>
public class ParcelStatusModel
{
    [Required, EnumDataType(typeof(ParcelStatus))]
    public ParcelStatus Status { get; set; }
}

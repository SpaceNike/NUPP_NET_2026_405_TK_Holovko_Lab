using System.ComponentModel.DataAnnotations;

namespace ParcelPoint.REST.Models;

/// <summary>Пункт видачі або поштомат у відповіді API.</summary>
public class PickupPointModel
{
    public Guid Id { get; set; }
    public string Type { get; set; } = "PickupPoint";
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int OpenHour { get; set; }
    public int CloseHour { get; set; }
    public int? FreeCells { get; set; }
}

/// <summary>Дані для створення або оновлення пункту видачі.</summary>
public class PickupPointEditModel
{
    [Required, StringLength(60)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Range(1, 10000)]
    public int Capacity { get; set; }

    [Range(0, 23)]
    public int OpenHour { get; set; } = 9;

    [Range(1, 24)]
    public int CloseHour { get; set; } = 20;
}

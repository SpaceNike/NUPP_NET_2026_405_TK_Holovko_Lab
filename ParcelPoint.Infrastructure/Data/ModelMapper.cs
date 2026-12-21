using ParcelPoint.Common.Models;
using ParcelPoint.Infrastructure.Models;

namespace ParcelPoint.Infrastructure.Data;

// Перетворення доменної моделі з ЛР1-2 у модель бази даних
public static class ModelMapper
{
    public static CustomerModel ToModel(this Customer c) => new()
    {
        Id = c.Id, FullName = c.FullName, Phone = c.Phone, BirthDate = c.BirthDate,
        Email = c.Email, LoyaltyPoints = c.LoyaltyPoints, RegisteredAt = c.RegisteredAt
    };

    public static CourierModel ToModel(this Courier c) => new()
    {
        Id = c.Id, FullName = c.FullName, Phone = c.Phone, BirthDate = c.BirthDate,
        VehicleType = c.VehicleType, Rating = c.Rating, DeliveredCount = c.DeliveredCount
    };

    public static PickupPointModel ToModel(this PickupPoint p) => p is ParcelLocker l
        ? new ParcelLockerModel
        {
            Id = l.Id, City = l.City, Address = l.Address, Capacity = l.Capacity, OpenHour = l.OpenHour,
            CloseHour = l.CloseHour, CellsCount = l.CellsCount, FreeCells = l.FreeCells, HasCardPayment = l.HasCardPayment
        }
        : new PickupPointModel
        {
            Id = p.Id, City = p.City, Address = p.Address, Capacity = p.Capacity, OpenHour = p.OpenHour, CloseHour = p.CloseHour
        };

    public static ParcelModel ToModel(this Parcel p) => new()
    {
        Id = p.Id, TrackingNumber = p.TrackingNumber, WeightKg = p.WeightKg, DeclaredValue = p.DeclaredValue,
        Status = p.Status, CreatedAt = DateTime.Now, CustomerId = p.CustomerId, PickupPointId = p.PickupPointId,
        CourierId = p.CourierId
    };
}

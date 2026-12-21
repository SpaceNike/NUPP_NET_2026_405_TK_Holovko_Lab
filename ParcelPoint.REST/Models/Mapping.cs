using Db = ParcelPoint.Infrastructure.Models;

namespace ParcelPoint.REST.Models;

public static class Mapping
{
    public static CustomerModel ToApi(this Db.CustomerModel c) => new()
    {
        Id = c.Id, FullName = c.FullName, Phone = c.Phone, Email = c.Email,
        LoyaltyPoints = c.LoyaltyPoints, RegisteredAt = c.RegisteredAt
    };

    public static ParcelModel ToApi(this Db.ParcelModel p) => new()
    {
        Id = p.Id, TrackingNumber = p.TrackingNumber, WeightKg = p.WeightKg, DeclaredValue = p.DeclaredValue,
        Status = p.Status.ToString(), CreatedAt = p.CreatedAt, CustomerId = p.CustomerId,
        PickupPointId = p.PickupPointId, CourierId = p.CourierId
    };

    public static PickupPointModel ToApi(this Db.PickupPointModel p) => new()
    {
        Id = p.Id, Type = p is Db.ParcelLockerModel ? "ParcelLocker" : "PickupPoint", City = p.City,
        Address = p.Address, Capacity = p.Capacity, OpenHour = p.OpenHour, CloseHour = p.CloseHour,
        FreeCells = (p as Db.ParcelLockerModel)?.FreeCells
    };
}

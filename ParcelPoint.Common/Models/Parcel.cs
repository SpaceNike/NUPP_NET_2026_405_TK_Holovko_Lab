namespace ParcelPoint.Common.Models;

// делегат: обробник зміни статусу посилки
public delegate void ParcelStatusChangedHandler(Parcel parcel, ParcelStatus oldStatus, ParcelStatus newStatus);

/// <summary>
/// Посилка, яку кур'єр привозить у пункт видачі, а клієнт забирає.
/// </summary>
public class Parcel : Entity
{
    // статичне поле: префікс трек-номера
    private static readonly string TrackingPrefix;
    private static int _sequence;

    // статичний конструктор
    static Parcel()
    {
        TrackingPrefix = "PP";
        // початкове значення лічильника випадкове, щоб номери не повторювались між запусками програми
        _sequence = Random.Shared.Next(100, 9000) * 100;
    }

    public string TrackingNumber { get; set; }
    public double WeightKg { get; set; }
    public decimal DeclaredValue { get; set; }
    [System.Text.Json.Serialization.JsonInclude]
    public ParcelStatus Status { get; private set; }
    public Guid CustomerId { get; set; }
    public Guid PickupPointId { get; set; }
    public Guid? CourierId { get; set; }

    // подія: виникає при зміні статусу
    public event ParcelStatusChangedHandler? StatusChanged;

    // конструктор
    public Parcel()
    {
        TrackingNumber = GenerateTrackingNumber();
        Status = ParcelStatus.Created;
    }

    // конструктор
    public Parcel(double weightKg, decimal declaredValue, Guid customerId, Guid pickupPointId) : this()
    {
        WeightKg = weightKg;
        DeclaredValue = declaredValue;
        CustomerId = customerId;
        PickupPointId = pickupPointId;
    }

    // статичний метод
    public static string GenerateTrackingNumber() =>
        $"{TrackingPrefix}{DateTime.Now:yyMMdd}{Interlocked.Increment(ref _sequence)}";

    // метод
    public void ChangeStatus(ParcelStatus newStatus)
    {
        if (newStatus == Status) return;
        var old = Status;
        Status = newStatus;
        StatusChanged?.Invoke(this, old, newStatus);
    }

    // метод
    public decimal CalculateDeliveryPrice() => 50m + (decimal)Math.Ceiling(WeightKg) * 15m;

    public override string Describe() =>
        $"Parcel {TrackingNumber}: {WeightKg} кг, оголошена вартість {DeclaredValue} грн, статус {Status}";

    // статичний метод: створює посилку зі згенерованими даними
    public static Parcel CreateNew() =>
        new(Math.Round(0.1 + RandomData.Rnd.NextDouble() * 29.9, 2),
            Math.Round((decimal)(RandomData.Rnd.NextDouble() * 20000), 2),
            Guid.NewGuid(), Guid.NewGuid());
}

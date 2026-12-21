namespace ParcelPoint.Infrastructure.Models;

// Поштомат наслідується від пункту видачі (Table-per-Type)
public class ParcelLockerModel : PickupPointModel
{
    public int CellsCount { get; set; }
    public int FreeCells { get; set; }
    public bool HasCardPayment { get; set; }
}

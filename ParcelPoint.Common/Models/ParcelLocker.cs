namespace ParcelPoint.Common.Models;

/// <summary>
/// Поштомат: різновид пункту видачі, що працює цілодобово і має комірки.
/// </summary>
public class ParcelLocker : PickupPoint
{
    public int CellsCount { get; set; }
    public int FreeCells { get; set; }
    public bool HasCardPayment { get; set; }

    // конструктор
    public ParcelLocker() { OpenHour = 0; CloseHour = 24; }

    // конструктор
    public ParcelLocker(string city, string address, int cellsCount, bool hasCardPayment)
        : base(city, address, cellsCount, 0, 24)
    {
        CellsCount = cellsCount;
        FreeCells = cellsCount;
        HasCardPayment = hasCardPayment;
    }

    // метод
    public bool TryOccupyCell()
    {
        if (FreeCells == 0) return false;
        FreeCells--;
        return true;
    }

    public override string Describe() => base.Describe() + $", вільних комірок {FreeCells}/{CellsCount}";
}

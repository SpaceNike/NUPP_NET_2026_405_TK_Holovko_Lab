namespace ParcelPoint.Common.Models;

/// <summary>
/// Базовий клас для всіх сутностей моделі. Містить унікальний ідентифікатор.
/// </summary>
public abstract class Entity
{
    // статичне поле: лічильник створених сутностей усіх типів
    public static int TotalCreated;

    // статичний конструктор
    static Entity()
    {
        TotalCreated = 0;
    }

    public Guid Id { get; set; }

    // конструктор
    protected Entity()
    {
        Id = Guid.NewGuid();
        Interlocked.Increment(ref TotalCreated);
    }

    // метод
    public virtual string Describe() => $"{GetType().Name} {Id}";

    public override string ToString() => Describe();
}

using ParcelPoint.Common.Models;

namespace ParcelPoint.Common.Extensions;

public static class ParcelExtensions
{
    // метод розширення: чи потрібна страховка для посилки
    public static bool NeedsInsurance(this Parcel parcel, decimal limit = 1000m) => parcel.DeclaredValue > limit;

    // метод розширення: короткий опис будь-якої колекції сутностей
    public static string ToShortList<T>(this IEnumerable<T> items) where T : Entity =>
        string.Join(Environment.NewLine, items.Select((x, i) => $"  {i + 1}. {x.Describe()}"));
}

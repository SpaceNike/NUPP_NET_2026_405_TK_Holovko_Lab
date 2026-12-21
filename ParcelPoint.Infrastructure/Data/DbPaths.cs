namespace ParcelPoint.Infrastructure.Data;

public static class DbPaths
{
    public const string FileName = "parcelpoint.db";

    // Знаходить корінь рішення (папку з ParcelPoint.sln), щоб усі проєкти працювали з одним файлом БД
    public static string SolutionRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !dir.GetFiles("ParcelPoint.sln").Any()) dir = dir.Parent;
        if (dir != null) return dir.FullName;
        dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir != null && !dir.GetFiles("ParcelPoint.sln").Any()) dir = dir.Parent;
        return dir?.FullName ?? Directory.GetCurrentDirectory();
    }

    public static string DefaultConnectionString => $"Data Source={Path.Combine(SolutionRoot(), FileName)}";
}

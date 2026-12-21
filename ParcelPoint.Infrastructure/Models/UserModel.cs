using Microsoft.AspNetCore.Identity;

namespace ParcelPoint.Infrastructure.Models;

/// <summary>
/// Користувач системи (ASP.NET Core Identity). Може бути пов'язаний з клієнтом пункту видачі.
/// </summary>
public class UserModel : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Guid? CustomerId { get; set; }
    public CustomerModel? Customer { get; set; }
}

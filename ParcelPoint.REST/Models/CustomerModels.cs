using System.ComponentModel.DataAnnotations;

namespace ParcelPoint.REST.Models;

/// <summary>Клієнт у відповіді API.</summary>
public class CustomerModel
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int LoyaltyPoints { get; set; }
    public DateTime RegisteredAt { get; set; }
}

/// <summary>Дані для створення клієнта (без Id, балів і дати реєстрації).</summary>
public class CustomerCreateModel
{
    [Required, StringLength(150, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }
}

/// <summary>Дані для оновлення клієнта.</summary>
public class CustomerUpdateModel
{
    [Required, StringLength(150, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Range(0, 100000)]
    public int LoyaltyPoints { get; set; }
}

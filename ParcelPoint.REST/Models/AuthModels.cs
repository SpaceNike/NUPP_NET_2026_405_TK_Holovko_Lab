using System.ComponentModel.DataAnnotations;

namespace ParcelPoint.REST.Models;

/// <summary>Призначення ролі користувачу.</summary>
public class AssignRoleModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;
}

/// <summary>Інформація про поточного користувача.</summary>
public class MeModel
{
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public IEnumerable<string> Roles { get; set; } = Array.Empty<string>();
    public Guid? CustomerId { get; set; }
}

/// <summary>Прив'язка облікового запису до клієнта.</summary>
public class LinkCustomerModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public Guid CustomerId { get; set; }
}

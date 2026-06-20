using Microsoft.AspNetCore.Identity;

namespace EasyService.Web.Models;

/// <summary>
/// Пользователь системы. Роли: Admin, CompanyManager, Client.
/// </summary>
public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    /// <summary>FK → Company (заполняется для менеджеров компании)</summary>
    public int? CompanyId { get; set; }
    public Company? Company { get; set; }

    /// <summary>FK → Client (заполняется для заказчиков)</summary>
    public int? ClientId { get; set; }
    public Client? Client { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

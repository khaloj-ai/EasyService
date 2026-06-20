using System.ComponentModel.DataAnnotations;

namespace EasyService.Web.Models;

/// <summary>
/// Заказчик ремонта (физ. или юр. лицо).
/// </summary>
public class Client
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Phone { get; set; }

    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public ICollection<RepairOrder> RepairOrders { get; set; } = [];
    public AppUser? User { get; set; }
}

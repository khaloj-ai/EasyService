using System.ComponentModel.DataAnnotations;

namespace EasyService.Web.Models;

/// <summary>
/// Компания, осуществляющая ремонт.
/// </summary>
public class Company
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(12)]
    public string? Inn { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? ContactPhone { get; set; }

    [MaxLength(100)]
    public string? ContactEmail { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public ICollection<AppUser> Users { get; set; } = [];
    public ICollection<RepairOrder> RepairOrders { get; set; } = [];
}

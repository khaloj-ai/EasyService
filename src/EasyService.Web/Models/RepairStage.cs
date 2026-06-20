using System.ComponentModel.DataAnnotations;

namespace EasyService.Web.Models;

/// <summary>
/// Этап выполнения заказа (позволяет показывать прогресс клиенту).
/// </summary>
public class RepairStage
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    /// <summary>Порядок отображения</summary>
    public int SortOrder { get; set; }

    // FK
    public int RepairOrderId { get; set; }
    public RepairOrder RepairOrder { get; set; } = null!;

    public string? CreatedByUserId { get; set; }
    public AppUser? CreatedByUser { get; set; }
}

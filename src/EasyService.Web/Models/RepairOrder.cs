using System.ComponentModel.DataAnnotations;

namespace EasyService.Web.Models;

public enum RepairOrderStatus
{
    New = 0,
    InProgress = 1,
    OnHold = 2,
    Completed = 3,
    Cancelled = 4
}

/// <summary>
/// Заказ на ремонт.
/// </summary>
public class RepairOrder
{
    public int Id { get; set; }

    /// <summary>Уникальный номер заказа (для отображения клиенту)</summary>
    [MaxLength(50)]
    public string OrderNumber { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Объект ремонта (адрес, оборудование и т.п.)</summary>
    [MaxLength(500)]
    public string? ObjectInfo { get; set; }

    public RepairOrderStatus Status { get; set; } = RepairOrderStatus.New;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? PlannedCompletionDate { get; set; }

    public decimal? EstimatedCost { get; set; }
    public decimal? ActualCost { get; set; }

    // FK
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    /// <summary>Ответственный менеджер/исполнитель</summary>
    public string? AssignedUserId { get; set; }
    public AppUser? AssignedUser { get; set; }

    // Навигационные свойства
    public ICollection<RepairStage> Stages { get; set; } = [];
}

using System.ComponentModel.DataAnnotations;

namespace WebAppDiplomchick.DTOs;

public class MaintenanceCreateDto
{
    [Range(1, int.MaxValue)]
    public int EquipmentId { get; set; }

    [Required]
    public DateTime ScheduledDate { get; set; }
}

public class MaintenanceCompleteDto
{
    public DateTime? CompletedDate { get; set; }
}

public class MaintenanceReadDto
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = null!;
    public string SerialNumber { get; set; } = null!;
    public DateTime ScheduledDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public string Status { get; set; } = null!;
}

public class MaintenanceNotificationDto
{
    public int MaintenanceId { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = null!;
    public DateTime ScheduledDate { get; set; }
    public int DelayDays { get; set; }
    public string Severity { get; set; } = null!;
    public string Message { get; set; } = null!;
}
